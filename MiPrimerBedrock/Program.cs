using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon;
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;

// 1. Configurar la región de AWS y el perfil SSO utilizado
// Si usas el perfil 'default', no es necesario pasar el perfil explicitamente.
var config = new AmazonBedrockRuntimeConfig
{
    RegionEndpoint = RegionEndpoint.EUWest1 // Cambia por tu región (ej. EUWest1, USWest2)
};

// 2. Instanciar el cliente. Detecta automáticamente tu sesión de 'aws sso login'
using var bedrockClient = new AmazonBedrockRuntimeClient(config);

Console.WriteLine("--- Conectando con Amazon Bedrock ---");
Console.Write("Escribe tu pregunta/prompt: ");
string? promptUsuario = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(promptUsuario))
{
    Console.WriteLine("\nEl modelo está respondiendo...\n");

    // 3. Identificador del modelo en Bedrock (ej. Claude 3.5 Sonnet v2)
    string modelId = "us.anthropic.claude-sonnet-4-5-20250929-v1:0"; 
    // Opción alternativa económica: "us.anthropic.claude-3-haiku-20240307-v1:0"

    // 4. Armar la petición usando la API unificada 'ConverseStream'
    var request = new ConverseStreamRequest
    {
        ModelId = modelId,
        Messages =
        [
            new Message
            {
                Role = ConversationRole.User,
                Content =
                [
                    new ContentBlock { Text = promptUsuario }
                ]
            }
        ],
        InferenceConfig = new InferenceConfiguration
        {
            MaxTokens = 500,
            Temperature = 0.7f
        }
    };

    try
    {
        // 5. Enviar la consulta en modo Streaming (efecto máquina de escribir)
        var response = await bedrockClient.ConverseStreamAsync(request);

        foreach (var chunk in response.Stream)
        {
            if (chunk is ContentBlockDeltaEvent delta)
            {
                Console.Write(delta.Delta.Text);
            }
        }

        Console.WriteLine("\n\n--- Fin de la respuesta ---");
    }
    catch (AmazonBedrockRuntimeException ex)
    {
        Console.WriteLine($"\nError de Bedrock: {ex.Message}");
        Console.WriteLine("Asegúrate de tener acceso habilitado al modelo en la consola de AWS Bedrock.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError de autenticación/red: {ex.Message}");
    }
}