using System.Collections.Generic;
using System.Text;

namespace Empresa.Figuras
{
    public class Coleccion
    {
        private string nombreColeccion;
        private List<Figura> listaFiguras;

        // Constructor
        public Coleccion(string nombreColeccion)
        {
            this.nombreColeccion = nombreColeccion;
            listaFiguras = new List<Figura>();
        }

        // Propiedad
        public string NombreColeccion
        {
            get { return nombreColeccion; }
            set { nombreColeccion = value; }
        }

        // Añadir figura
        public void AñadirFigura(Figura fig)
        {
            listaFiguras.Add(fig);
        }

        // Subir precio por ID
        public void SubirPrecio(double cantidad, string id)
        {
            foreach (Figura f in listaFiguras)
            {
                if (f.Codigo == id)
                {
                    f.SubirPrecio(cantidad);
                }
            }
        }

        // Mostrar todas las figuras
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Colección: " + nombreColeccion);

            foreach (Figura f in listaFiguras)
            {
                sb.AppendLine(f.ToString());
            }

            return sb.ToString();
        }

        // Figuras con capa
        public string ConCapa()
        {
            StringBuilder sb = new StringBuilder();

            foreach (Figura f in listaFiguras)
            {
                if (f.Superheroe.Capa)
                {
                    sb.AppendLine(f.ToString());
                }
            }

            return sb.ToString();
        }

        // Figura más valiosa
        public Figura? MasValioso()
{
    if (listaFiguras.Count == 0) return null;

        Figura mayor = listaFiguras[0];

        foreach (Figura f in listaFiguras)
        {
        if (f.Precio > mayor.Precio)
            {
            mayor = f;
            }
        }

        return mayor;
}

        // Valor total
        public double GetValorColeccion()
        {
            double total = 0;

            foreach (Figura f in listaFiguras)
            {
                total += f.Precio;
            }

            return total;
        }

        // Volumen total
        public double GetVolumenColeccion()
        {
            double total = 0;

            foreach (Figura f in listaFiguras)
            {
                total += f.Dimension.GetVolumen();
            }

            return total + 200;
        }
    }
}