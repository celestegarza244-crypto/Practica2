
using System;
using System.IO;

class Program
{
    static void Main()
    {
        // Definir el nombre de la carpeta a crear
        string directoryPath = "XLS";

        // Verifica si la carpeta existe; si no, la crea
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
            Console.WriteLine($"Carpeta '{directoryPath}' creada.");
        }

        // Obtener todos los archivos de la carpeta actual
        string[] files = Directory.GetFiles(Directory.GetCurrentDirectory());

        foreach (string file in files)
        {
            // Verifica si el archivo es un archivo de Excel
            if (file.EndsWith(".xls") || file.EndsWith(".xlsx"))
            {
                string fileName = Path.GetFileName(file); //
                string destinationPath = Path.Combine(directoryPath, fileName); // 

                File.Move(file, destinationPath); // 
                Console.WriteLine($"Archivo '{fileName}' movido a la carpeta '{directoryPath}'.");
            }
        }

        Console.WriteLine("Proceso completado.");
    }
}