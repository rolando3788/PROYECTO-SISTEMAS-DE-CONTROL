using System;
using System.Collections.Generic;

namespace SistemaControlInscripcionesCursos
{
    class Program
    {
        static List<Estudiante> estudiantes = new List<Estudiante>();
        static List<Docente> docentes = new List<Docente>();
        static List<Curso> cursos = new List<Curso>();

        static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion != 6)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE CONTROL DE INSCRIPCIONES ===");
                Console.WriteLine("1. Registrar Estudiante");
                Console.WriteLine("2. Registrar Docente");
                Console.WriteLine("3. Registrar Curso");
                Console.WriteLine("4. Inscribir Estudiante en Curso");
                Console.WriteLine("5. Ver Cursos");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1: RegistrarEstudiante(); break;
                    case 2: RegistrarDocente(); break;
                    case 3: RegistrarCurso(); break;
                    case 4: InscribirEstudiante(); break;
                    case 5: VerCursos(); break;
                }
            }
        }

        static void RegistrarEstudiante()
        {
            Estudiante e = new Estudiante();

            Console.Write("ID: ");
            int.TryParse(Console.ReadLine(), out int id);
            e.Id = id;

            Console.Write("Nombre: ");
            e.Nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            e.Apellido = Console.ReadLine();

            Console.Write("Carrera: ");
            e.Carrera = Console.ReadLine();

            estudiantes.Add(e);
        }

        static void RegistrarDocente()
        {
            Docente d = new Docente();

            Console.Write("ID: ");
            int.TryParse(Console.ReadLine(), out int id);
            d.Id = id;

            Console.Write("Nombre: ");
            d.Nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            d.Apellido = Console.ReadLine();

            Console.Write("Especialidad: ");
            d.Especialidad = Console.ReadLine();

            docentes.Add(d);
        }

        static void RegistrarCurso()
        {
            if (docentes.Count == 0) return;

            Curso c = new Curso();

            Console.Write("Código: ");
            c.Codigo = Console.ReadLine();

            Console.Write("Nombre del Curso: ");
            c.Nombre = Console.ReadLine();

            for (int i = 0; i < docentes.Count; i++)
                Console.WriteLine($"{i}. {docentes[i].Nombre}");

            int.TryParse(Console.ReadLine(), out int indiceDocente);

            if (indiceDocente >= 0 && indiceDocente < docentes.Count)
                c.DocenteAsignado = docentes[indiceDocente];

            cursos.Add(c);
        }

        static void InscribirEstudiante()
        {
            if (estudiantes.Count == 0 || cursos.Count == 0) return;

            for (int i = 0; i < estudiantes.Count; i++)
                Console.WriteLine($"{i}. {estudiantes[i].Nombre}");

            int.TryParse(Console.ReadLine(), out int ie);

            for (int i = 0; i < cursos.Count; i++)
                Console.WriteLine($"{i}. {cursos[i].Nombre}");

            int.TryParse(Console.ReadLine(), out int ic);

            if (ie >= 0 && ie < estudiantes.Count && ic >= 0 && ic < cursos.Count)
                cursos[ic].Estudiantes.Add(estudiantes[ie]);
        }

        static void VerCursos()
        {
            foreach (Curso c in cursos)
            {
                Console.WriteLine($"Curso: {c.Nombre}");
                Console.WriteLine($"Docente: {c.DocenteAsignado?.Nombre}");

                foreach (Estudiante e in c.Estudiantes)
                    Console.WriteLine($"- {e.Nombre}");

                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
