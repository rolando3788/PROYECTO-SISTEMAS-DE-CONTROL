using System;

namespace SistemaControlInscripcionesCursos
{
    class Persona
    {
        private int id;
        private string nombre;
        private string apellido;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
    }
}
