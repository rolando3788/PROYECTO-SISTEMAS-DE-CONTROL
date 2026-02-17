using System.Collections.Generic;

namespace SistemaControlInscripcionesCursos
{
    class Curso
    {
        private string codigo;
        private string nombre;
        private Docente docenteAsignado;
        private List<Estudiante> estudiantes;

        public Curso()
        {
            estudiantes = new List<Estudiante>();
        }

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public Docente DocenteAsignado
        {
            get { return docenteAsignado; }
            set { docenteAsignado = value; }
        }

        public List<Estudiante> Estudiantes
        {
            get { return estudiantes; }
        }
    }
}
