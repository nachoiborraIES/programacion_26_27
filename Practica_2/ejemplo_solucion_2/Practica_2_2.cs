/* Programa que le pide al usuario los kilómetros recorridos,
 * litros de combustible consumidos y precio del litro de combustible
 * hasta que sean correctos y calcula el consumo medio
 * y la eficiencia del coche. */


using System;

class Ejercicio
{
    static void Main()
    {
        int tramos;
        
        double km = 0, litros = 0, precio = 0;
        double kmTotales = 0, litrosTotales = 0;

        double consumo, costeTotal;
        double consumoRedondeado;

        bool correcto = false;
        bool eficiente = false;

        try
        {
            Console.Write("Indica cuántos tramos tuvo tu viaje: ");
            tramos = Convert.ToInt32(Console.ReadLine());
            if (tramos > 0)
            {
                for (int tramo = 1; tramo <= tramos; tramo++)
                {
                    Console.WriteLine("--- Tramo {0} ---", tramo);
                    Console.Write("Kilómetros recorridos: ");

                    do
                    {
                        try
                        {
                            km = Convert.ToDouble(Console.ReadLine());
                            if(km > 0)
                            {
                                kmTotales += km;
                                correcto = true;
                            }
                            else
                            {
                                Console.Write("Error: El valor debe ser "
                                    + "mayor que 0. Introdúcelo de nuevo: ");
                            }
                        }

                        catch(Exception)
                        {
                            Console.Write("Error: Entrada no válida." +
                                " Introduce un número real: ");
                        }
                    }

                    while(!correcto);
                    correcto = false;

                    Console.Write("Litros consumidos: ");

                    do
                    {
                        try
                        {
                            litros = Convert.ToDouble(Console.ReadLine());
                            if(litros > 0)
                            {
                                litrosTotales += litros;
                                correcto = true;
                            }
                            else
                            {
                                Console.Write("Error: El valor debe ser "
                                    + "mayor que 0. Introdúcelo de nuevo: ");
                            }
                        }

                        catch(Exception)
                        {
                            Console.Write("Error: Entrada no válida. " +
                                "Introduce un número real: ");
                        }
                    }

                    while(!correcto);
                    correcto = false;
                }
                Console.Write("Introduce el precio " +
                    "del litro de combustible (€/L): ");
                do
                {
                    try
                    {
                        precio = Convert.ToDouble(Console.ReadLine());
                        if(precio >= 0.5 && precio <= 3.0)
                        {
                            correcto = true;
                        }
                        else
                        {
                            Console.Write("Error: El valor debe ser "
                                + "un número entre 0.5 y 3.0: ");
                        }
                    }
                    
                    catch(Exception)
                    {
                        Console.Write("Error: Entrada no válida." +
                            " Introduce un número real: ");
                    }
                }
                while(!correcto);

                correcto = false;
                consumo = (litrosTotales / kmTotales) * 100;
                costeTotal = litrosTotales * precio;
                consumoRedondeado =
                    Convert.ToDouble(consumo.ToString("N1"));
                
                if (consumoRedondeado < 6.0)
                {
                    eficiente = true;
                }

                Console.WriteLine("================ RESUMEN DEL VIAJE " + 
                    "================");
                Console.WriteLine("Distancia total: " +
                    kmTotales.ToString("N2") + " km");
                Console.WriteLine("Combustible total: " +
                    litrosTotales.ToString("N2") + " L");
                Console.WriteLine("Consumo medio: " +
                    consumo.ToString("N2") + " L/100km");
                Console.WriteLine("Coste total del viaje: " +
                    costeTotal.ToString("N2") + " €");
                Console.Write("¿Vehículo eficiente?: " +
                    (eficiente? "SI": "NO"));
            }
            else
            {
                Console.WriteLine("Error: número de tramos incorrecto");
            }
        }
        
        catch (Exception)
        {
            Console.WriteLine("Error: número de tramos incorrecto");
        }
    }
}
