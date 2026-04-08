namespace Empresa.Figuras
{
    public class Figura
    {
        private string codigo;
        private double precio;
        private Superheroe superheroe;
        private Dimension dimension;

        // Constructor
        public Figura(string codigo, double precio, Dimension dimension, Superheroe superheroe)
        {
            this.codigo = codigo;
            this.precio = precio;
            this.dimension = dimension;
            this.superheroe = superheroe;
        }

        // Propiedades
        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public Superheroe Superheroe
        {
            get { return superheroe; }
            set { superheroe = value; }
        }

        public Dimension Dimension
        {
            get { return dimension; }
            set { dimension = value; }
        }

        // Subir precio
        public void SubirPrecio(double cantidad)
        {
            precio += cantidad;
        }

        public override string ToString()
        {
            return $"Código: {codigo}, Precio: {precio}, {superheroe}, {dimension}";
        }
    }
}