using System;

namespace Empresa.Figuras
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear superhéroe
            Superheroe batman = new Superheroe("Batman");
            batman.Descripcion = "Traje negro";
            batman.Capa = true;

            // Crear dimensión
            Dimension dim = new Dimension(10, 5, 3);

            // Crear figura
            Figura figura1 = new Figura("F001", 100, dim, batman);

            // Crear colección
            Coleccion coleccion = new Coleccion("DC Comics");

            // Añadir figura
            coleccion.AñadirFigura(figura1);

            // Mostrar datos
            Console.WriteLine(coleccion.ToString());
            Console.WriteLine("Valor total: " + coleccion.GetValorColeccion());
            Console.WriteLine("Volumen total: " + coleccion.GetVolumenColeccion());

            Console.WriteLine("Figura más valiosa:");
            Console.WriteLine(coleccion.MasValioso());

            Console.WriteLine("Presioná una tecla para salir...");
            Console.ReadKey();
        }
    }
}