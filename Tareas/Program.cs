using System;
using System.Collections.Generic;
using System.Net.Http;
using System.IO;
using System.Text.Json;   
using CodeTarea;

class Program{
    static async Task Main (string[] args){
        HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync("https://jsonplaceholder.typicode.com/todos/");
        response.EnsureSuccessStatusCode();
        string respuesta = await response.Content.ReadAsStringAsync();
        List<Tarea> tareas = JsonSerializer.Deserialize<List<Tarea>>(respuesta);
        Console.WriteLine("Tareas pendientes");
        foreach (Tarea tarea in tareas)
        {
            if(!tarea.completed)
            {
                Console.WriteLine("Titulo: " + tarea.title + " Estado: pendiente");
            }
        }
        Console.WriteLine("Tareas completadas");    
        foreach (Tarea tarea in tareas)
        {
            if(tarea.completed)
            {
                Console.WriteLine("Titulo: " + tarea.title + " Estado: completada");
            }
        }
        var opciones = new JsonSerializerOptions { WriteIndented = true };
        
        // Convertimos la lista de objetos nuevamente a una cadena de texto JSON
        string jsonOutput = JsonSerializer.Serialize(tareas, opciones);
        
        // Guardamos el archivo en el directorio de ejecución de la aplicación
        string nombreArchivo = "tareas.json";
        File.WriteAllText(nombreArchivo, jsonOutput);
        
        Console.WriteLine($"\n El archivo se guardó con éxito en: {Path.GetFullPath(nombreArchivo)}");
    }
}