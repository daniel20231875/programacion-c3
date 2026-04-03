using System;
using System.Collections.Generic;
using System.Linq;

class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
}

class Program
{
    static List<Estudiante> estudiantes = new List<Estudiante>();
    static int contadorId = 1;

    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n--- CRUD ESTUDIANTES ---");
            Console.WriteLine("1. Crear");
            Console.WriteLine("2. Listar");
            Console.WriteLine("3. Editar");
            Console.WriteLine("4. Eliminar");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Crear(); break;
                case 2: Listar(); break;
                case 3: Editar(); break;
                case 4: Eliminar(); break;
            }

        } while (opcion != 5);
    }

    static void Crear()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        estudiantes.Add(new Estudiante
        {
            Id = contadorId++,
            Nombre = nombre
        });

        Console.WriteLine("Estudiante agregado.");
    }

    static void Listar()
    {
        Console.WriteLine("\nLista de estudiantes:");
        foreach (var e in estudiantes)
        {
            Console.WriteLine($"ID: {e.Id} - Nombre: {e.Nombre}");
        }
    }

    static void Editar()
    {
        Console.Write("Ingrese ID: ");
        int id = int.Parse(Console.ReadLine());

        var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

        if (estudiante != null)
        {
            Console.Write("Nuevo nombre: ");
            estudiante.Nombre = Console.ReadLine();
            Console.WriteLine("Actualizado.");
        }
        else
        {
            Console.WriteLine("No encontrado.");
        }
    }

    static void Eliminar()
    {
        Console.Write("Ingrese ID: ");
        int id = int.Parse(Console.ReadLine());

        var estudiante = estudiantes.FirstOrDefault(e => e.Id == id);

        if (estudiante != null)
        {
            estudiantes.Remove(estudiante);
            Console.WriteLine("Eliminado.");
        }
        else
        {
            Console.WriteLine("No encontrado.");
        }
    }
}
