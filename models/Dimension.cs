namespace Empresa.Figuras
{
    public class Dimension
    {
        private double alto;
        private double ancho;
        private double profundidad;

        // Constructor vacío
        public Dimension()
        {
            alto = 0;
            ancho = 0;
            profundidad = 0;
        }

        // Constructor con parámetros
        public Dimension(double alto, double ancho, double profundidad)
        {
            this.alto = alto;
            this.ancho = ancho;
            this.profundidad = profundidad;
        }

        // Propiedades
        public double Alto
        {
            get { return alto; }
            set { alto = value; }
        }

        public double Ancho
        {
            get { return ancho; }
            set { ancho = value; }
        }

        public double Profundidad
        {
            get { return profundidad; }
            set { profundidad = value; }
        }

        // Método volumen
        public double GetVolumen()
        {
            return alto * ancho * profundidad;
        }

        public override string ToString()
        {
            return $"Alto: {alto}, Ancho: {ancho}, Profundidad: {profundidad}, Volumen: {GetVolumen()}";
        }
    }
}