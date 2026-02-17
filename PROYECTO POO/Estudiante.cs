namespace SistemaControlInscripcionesCursos
{
    class Estudiante : Persona
    {
        private string carrera;

        public string Carrera
        {
            get { return carrera; }
            set { carrera = value; }
        }
    }
}
