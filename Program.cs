
namespace MaquinaExpendedora
{
    class Producto
    {
        // Variables
        public string nombre;
        public double precio;
        public int existencia;

        // Constructor
        public Producto(string nombre, double precio, int existencia)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

        // Método para comprar
        public void Comprar(int cantidad)
        {
            if (cantidad <= existencia)
            {
                double total = cantidad * precio;

                existencia = existencia - cantidad;

                Console.WriteLine("Compra realizada");
                Console.WriteLine("Total a pagar: $" + total);
            }
            else
            {
                Console.WriteLine("No hay suficiente inventario");
            }
        }

        // Método para abastecer
        public void Abastecer(int cantidad)
        {
            existencia = existencia + cantidad;

            Console.WriteLine("Inventario actualizado");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Productos
            Producto producto1 = new Producto("Coca Cola", 20, 10);
            Producto producto2 = new Producto("Sabritas", 18, 8);
            Producto producto3 = new Producto("Chocolate", 15, 5);
            Producto producto4 = new Producto("Agua", 12, 20);

            int opcion = 0;

            while (opcion != 4)
            {
                Console.WriteLine("\n--- MAQUINA EXPENDEDORA ---");
                Console.WriteLine("1. Ver productos");
                Console.WriteLine("2. Comprar producto");
                Console.WriteLine("3. Abastecer producto");
                Console.WriteLine("4. Salir");

                Console.Write("Selecciona una opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        Console.WriteLine("\nProductos disponibles:");

                        Console.WriteLine("1. " + producto1.nombre +
                            " Precio: $" + producto1.precio +
                            " Existencia: " + producto1.existencia);

                        Console.WriteLine("2. " + producto2.nombre +
                            " Precio: $" + producto2.precio +
                            " Existencia: " + producto2.existencia);

                        Console.WriteLine("3. " + producto3.nombre +
                            " Precio: $" + producto3.precio +
                            " Existencia: " + producto3.existencia);

                        Console.WriteLine("4. " + producto4.nombre +
                            " Precio: $" + producto4.precio +
                            " Existencia: " + producto4.existencia);

                        break;

                    case 2:

                        Console.WriteLine("\nSelecciona un producto");
                        Console.WriteLine("1. Coca Cola");
                        Console.WriteLine("2. Sabritas");
                        Console.WriteLine("3. Chocolate");
                        Console.WriteLine("4. Agua");

                        int producto = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Cantidad que deseas comprar: ");
                        int cantidad = Convert.ToInt32(Console.ReadLine());

                        if (producto == 1)
                        {
                            producto1.Comprar(cantidad);
                        }
                        else if (producto == 2)
                        {
                            producto2.Comprar(cantidad);
                        }
                        else if (producto == 3)
                        {
                            producto3.Comprar(cantidad);
                        }
                        else if (producto == 4)
                        {
                            producto4.Comprar(cantidad);
                        }
                        else
                        {
                            Console.WriteLine("Producto no valido");
                        }

                        break;

                    case 3:

                        Console.WriteLine("\nSelecciona un producto");
                        Console.WriteLine("1. Coca Cola");
                        Console.WriteLine("2. Sabritas");
                        Console.WriteLine("3. Chocolate");
                        Console.WriteLine("4. Agua");

                        int surtir = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Cantidad a agregar: ");
                        int agregar = Convert.ToInt32(Console.ReadLine());

                        if (surtir == 1)
                        {
                            producto1.Abastecer(agregar);
                        }
                        else if (surtir == 2)
                        {
                            producto2.Abastecer(agregar);
                        }
                        else if (surtir == 3)
                        {
                            producto3.Abastecer(agregar);
                        }
                        else if (surtir == 4)
                        {
                            producto4.Abastecer(agregar);
                        }
                        else
                        {
                            Console.WriteLine("Producto no valido");
                        }

                        break;

                    case 4:

                        Console.WriteLine("Programa terminado");
                        break;

                    default:

                        Console.WriteLine("Opcion no valida");
                        break;
                }
            }
        }
    }
}

