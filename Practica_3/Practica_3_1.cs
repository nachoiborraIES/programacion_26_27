/* 
 * Programa que gestiona un array sobredimensionado de hasta 50 productos
 * de un almacén
 */

using System;

class Ejercicio
{
    struct producto
    {
        public string codigo;
        public string nombre;
        public string categoria;
        public double precio;
        public ubicacion ubiProd;
    }

    struct ubicacion
    {
        public string pasillo;
        public int estanteria;
    }

    enum opciones {NUEVO_PRODUCTO = 1, BORRAR, PRODUCTOS_CATEGORIA,
        PRODUCTOS_PASILLO, SALIR}

    static void Main()
    {
        producto[] listaProductos = new producto[50];
        producto productoNuevo;

        int cantidad = 0, posicionBorrar;
        string categoriaBuscar, pasilloBuscar;

        opciones opcionUsuario = opciones.BORRAR;

        bool datoValido = false;
        bool encontrado = false;

        do
        {
            Console.WriteLine("1. Añadir un producto al final");
            Console.WriteLine("2. Borrar un producto por posición");
            Console.WriteLine("3. Mostrar productos por categoría");
            Console.WriteLine("4. Mostrar productos por pasillo");
            Console.WriteLine("5. Salir del programa");
            Console.WriteLine("Elige una opción:");

            opcionUsuario = (opciones)Convert.ToInt32(Console.ReadLine());
            
            switch (opcionUsuario)
            {
                case opciones.NUEVO_PRODUCTO:
                
                    if (cantidad < listaProductos.Length)
                    {
                        datoValido = false;
                        do
                        {
                            Console.WriteLine("Código: ");
                            productoNuevo.codigo = Console.ReadLine();

                            if (productoNuevo.codigo != "")
                            {
                                datoValido = true;
                            }
                        }
                        while (!datoValido);

                        datoValido = false;
                        do
                        {
                            Console.WriteLine("Nombre: ");
                            productoNuevo.nombre = Console.ReadLine();

                            if (productoNuevo.nombre != "")
                            {
                                datoValido = true;
                            }
                        }
                        while (!datoValido);
                        
                        datoValido = false;
                        do
                        {
                            Console.WriteLine("Categoría: ");
                            productoNuevo.categoria = Console.ReadLine();

                            if (productoNuevo.categoria != "")
                            {
                                datoValido = true;
                            }
                        }
                        while (!datoValido);

                        datoValido = false;
                        // Esto es para que no se queje el compilador de valor
                        // no asignado, porque puede saltar el catch y no darle
                        // valor
                        productoNuevo.precio = 0;
                        do
                        {
                            Console.WriteLine("Precio: ");
                            try
                            {
                                productoNuevo.precio =
                                    Convert.ToDouble(Console.ReadLine());

                                if (productoNuevo.precio <= 0)
                                {
                                    Console.WriteLine("Debe ser mayor que 0");
                                }
                                else
                                {
                                    datoValido = true;
                                }
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Valor incorrecto");
                            }
                        }
                        while (!datoValido);
                        
                        datoValido = false;
                        do
                        {
                            Console.WriteLine("Pasillo: ");
                            productoNuevo.ubiProd.pasillo = Console.ReadLine();

                            if (productoNuevo.ubiProd.pasillo != "")
                            {
                                datoValido = true;
                            }
                        }
                        while (!datoValido);

                        datoValido = false;
                        // Mismo problema con valor no asignado que para precio
                        productoNuevo.ubiProd.estanteria = 0;
                        do
                        {
                            Console.WriteLine("Estantería: ");
                            try
                            {
                                productoNuevo.ubiProd.estanteria =
                                    Convert.ToInt32(Console.ReadLine());

                                if (productoNuevo.ubiProd.estanteria < 1
                                    || productoNuevo.ubiProd.estanteria > 100)
                                {
                                    Console.WriteLine("Debe ser entre 1 y 100");
                                }
                                else
                                {
                                    datoValido = true;
                                }
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Valor incorrecto");
                            }
                        }
                        while (!datoValido);

                        listaProductos[cantidad] = productoNuevo;
                        cantidad++;
                    }
                    else
                    {
                        Console.WriteLine("No caben más productos");
                    }
                    
                    break;

                case opciones.BORRAR:
                    
                    if(cantidad > 0)
                    {
                        for (int i = 0; i < cantidad; i++)
                        {
                            Console.Write("{0}. {1}, {2}, {3}, {4}, "
                                + "Pasillo {5} - Estantería {6}", i+1,
                                listaProductos[i].codigo,
                                listaProductos[i].nombre,
                                listaProductos[i].categoria,
                                listaProductos[i].precio,
                                listaProductos[i].ubiProd.pasillo,
                                listaProductos[i].ubiProd.estanteria);
                            Console.WriteLine();
                        }

                        Console.WriteLine("Posición del producto a borrar:");
                        datoValido = false;
                        do
                        {
                            try
                            {
                                posicionBorrar = 
                                    Convert.ToInt32(Console.ReadLine());
                                if (posicionBorrar >= 1
                                    && posicionBorrar <= cantidad)
                                {
                                    for (int i = posicionBorrar - 1;
                                        i < cantidad-1; i++)
                                    {
                                        listaProductos[i]
                                            = listaProductos[i+1];
                                    }
                                    cantidad--;
                                    datoValido = true;
                                }
                                else
                                {
                                    Console.WriteLine("Posición incorrecta");
                                }
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Valor incorrecto");
                            }
                        }
                        while (!datoValido);
                    } 
                    else
                    {
                        Console.WriteLine("La lista no tiene productos aún");
                    }
                    break;

                case opciones.PRODUCTOS_CATEGORIA:
                
                    if(cantidad > 0)
                    {
                        Console.WriteLine("Escribe la categoría:");
                        categoriaBuscar = Console.ReadLine();
                        encontrado = false;
                        for (int i = 0; i < cantidad; i++)
                        {
                            if (listaProductos[i].categoria == categoriaBuscar)
                            {
                                encontrado = true;
                                Console.Write("{0}, {1}, {2}, {3}, "
                                    + "Pasillo {4} - Estantería {5}",
                                    listaProductos[i].codigo,
                                    listaProductos[i].nombre,
                                    listaProductos[i].categoria,
                                    listaProductos[i].precio,
                                    listaProductos[i].ubiProd.pasillo,
                                    listaProductos[i].ubiProd.estanteria);
                                Console.WriteLine();
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("No existen productos "
                                + "de esa categoría");
                        }
                    }
                    else
                    {
                        Console.WriteLine("La lista no tiene productos aún");
                    }
                    break;

                case opciones.PRODUCTOS_PASILLO:
                    
                    if(cantidad > 0)
                    {
                        Console.WriteLine("Escribe el pasillo:");
                        pasilloBuscar = Console.ReadLine();
                        encontrado = false;
                        for (int i = 0; i < cantidad; i++)
                        {
                            if (listaProductos[i].ubiProd.pasillo
                                == pasilloBuscar)
                            {
                                encontrado = true;
                                Console.Write("{0}, {1}, {2}, {3}, "
                                    + "Pasillo {4} - Estantería {5}",
                                    listaProductos[i].codigo,
                                    listaProductos[i].nombre,
                                    listaProductos[i].categoria,
                                    listaProductos[i].precio,
                                    listaProductos[i].ubiProd.pasillo,
                                    listaProductos[i].ubiProd.estanteria);
                                Console.WriteLine();
                            }
                        }
                        if (!encontrado)
                        {
                            Console.WriteLine("No hay productos "
                                + "en ese pasillo");
                        }
                        encontrado = false;
                    }
                    else
                    {
                        Console.WriteLine("La lista no tiene productos aún");
                    }
                    break;

                case opciones.SALIR:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta");
                    break;
            }
            
            if(opcionUsuario != opciones.SALIR)
            {
                Console.WriteLine("Pulsa Intro para continuar...");
                Console.ReadLine();
                Console.Clear();
            }
        }
        while (opcionUsuario != opciones.SALIR);
    }
}
