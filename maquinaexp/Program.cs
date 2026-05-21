/* 
1. Tipo de datos: Elegi float para el uso del dinero porque puede que exista productos con numeros decimales,
el int lo ocupe por que el inventario no se pude dividir solo puede ser enteros

2.Encapsulamiento:Utilicé variables privadas y propiedades públicas con private set. Esto evita que el menú 
altere la existencia directamente. La única forma de 
modificar el inventario es respetando las validaciones de los  métodos Comprar() y Abastecer().

 */









namespace maquinaexp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto prod1 = new Producto("Galletas", 15.0f, 10);
            Producto prod2 = new Producto("Refresco", 20.0f, 5);
            Producto prod3 = new Producto("papa", 18.0f, 0); 
            Producto prod4 = new Producto("Chicles", 5.0f, 20);

            for (int continuar = 1; continuar == 1;)
            {
                Console.WriteLine("1. " + prod1.Nombre + " | $" + prod1.Precio + " | Pzs: " + prod1.Inventario);
                Console.WriteLine("2. " + prod2.Nombre + " | $" + prod2.Precio + " | Pzs: " + prod2.Inventario);
                Console.WriteLine("3. " + prod3.Nombre + " | $" + prod3.Precio + " | Pzs: " + prod3.Inventario);
                Console.WriteLine("4. " + prod4.Nombre + " | $" + prod4.Precio + " | Pzs: " + prod4.Inventario);
                Console.WriteLine("5. Surtir");
                Console.WriteLine("6. Salir");

                Console.Write("\nElige una opción: ");
                int opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 6)
                {
                    continuar = 0;
                }
                else if (opcion >= 1 && opcion <= 4)
                {
                    Console.Write("cuántas piezas vas a comprar?: ");
                    int cantidad = Convert.ToInt32(Console.ReadLine());
                    string mensaje = "";

                    if (opcion == 1) 
                    { 
                        mensaje = prod1.Comprar(cantidad); 
                    }
                    if (opcion == 2) 
                    {
                        mensaje = prod2.Comprar(cantidad); 
                    }
                    if (opcion == 3) 
                    {
                        mensaje = prod3.Comprar(cantidad); 
                    }
                    if (opcion == 4) 
                    {
                        mensaje = prod4.Comprar(cantidad);
                    }

                    Console.WriteLine("\n " + mensaje);
                }
                else if (opcion == 5)
                {
                    Console.Write("qué número de producto deseas surtir? (1 al 4): ");
                    int numProd = Convert.ToInt32(Console.ReadLine());

                    if (numProd >= 1 && numProd <= 4)
                    {
                        Console.Write("cuántas piezas vas a ingresar?: ");
                        int cantidadSurtir = Convert.ToInt32(Console.ReadLine());
                        string mensajeSurtir = "";

                        if (numProd == 1) 
                        {
                            mensajeSurtir = prod1.Abastecer(cantidadSurtir); 
                        }
                        if (numProd == 2) 
                        { 
                            mensajeSurtir = prod2.Abastecer(cantidadSurtir);
                        }
                        if (numProd == 3) 
                        { 
                            mensajeSurtir = prod3.Abastecer(cantidadSurtir);
                        }
                        if (numProd == 4) 
                        { 
                            mensajeSurtir = prod4.Abastecer(cantidadSurtir);
                        }

                        Console.WriteLine("\n " + mensajeSurtir);
                    }
                    else
                    {
                        Console.WriteLine("\n Producto incorrecto.");
                    }
                }
                else
                {
                    Console.WriteLine("\n Opción incorrecta");
                }
            }

        }
    }
}    
