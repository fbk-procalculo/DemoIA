using System;
using OllamaSharp;

// 1. Configurar la URL donde Ollama escucha localmente
var uri = new Uri("http://localhost:11434");

// 2. Crear el cliente indicando la URL y el nombre exacto del modelo que tienes en Ollama
//    (Cambia "llama3.2" por el modelo que tengas instalado, ej. "phi3", "mistral", "gemma2")
var ollama = new OllamaApiClient(uri, "qwen3:4b");

Console.WriteLine("--- Conectando con Ollama ---");
Console.Write("Escribe tu pregunta/prompt: ");
string? promptUsuario = Console.ReadLine();

if (!string.IsNullOrWhiteSpace(promptUsuario))
{
    Console.WriteLine("\nEl modelo está respondiendo...\n");

    // 3. Enviar el prompt. Usamos GenerateAsync para recibir la respuesta fluida (streaming)
    await foreach (var fragmento in ollama.GenerateAsync(promptUsuario))
    {
        // Imprime cada palabra/token a medida que el modelo lo va generando
        Console.Write(fragmento?.Response);
    }

    Console.WriteLine("\n\n--- Fin de la respuesta ---");
}