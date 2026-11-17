/*
 * Programa que calcula el consumo medio de un viaje
 * dividido en tramos, y el coste total de combustible.
 * Los datos y tramos se piden al usuario.
 */
 
using System;

public class Practica_2_2
{
    static void Main()
    {
        int numTramos = 0;
        float kmTramo, litrosTramo, precioLitro = 0,
        sumaKm = 0, sumaLitros = 0, consumoMedio, costeTotal;
        bool datoValido, eficiente;
        
        Console.Write("Indica cuántos tramos tuvo tu viaje: ");
        
        try
        {
            numTramos = Convert.ToInt32(Console.ReadLine());
        }
        catch (FormatException)
        {
            numTramos = 0;
        }
        
        if (numTramos <= 0)
        {
            Console.WriteLine("Error: número de tramos incorrecto");
        }
        else
        {
            for (int i = 1; i <= numTramos; i++)
            {
                Console.WriteLine("\n--- Tramo {0} ---", i);
                
                Console.Write("Kilómetros recorridos: ");
                do
                {
                    try
                    {
                        kmTramo = Convert.ToSingle(Console.ReadLine());
                        datoValido = kmTramo > 0;
                        
                        if (datoValido)
                        {
                            sumaKm += kmTramo;
                        }
                        else
                        {
                            Console.Write("Error: El valor debe ser mayor " +
                                "que 0. Introdúcelo de nuevo: ");
                        }
                    }
                    catch (FormatException)
                    {
                        Console.Write("Error: Entrada no válida. " + 
                            "Introduce un número real: ");
                        datoValido = false;
                    }
                } 
                while (!datoValido);
                
                Console.Write("Litros consumidos: ");
                do
                {
                    try
                    {
                        litrosTramo = Convert.ToSingle(Console.ReadLine());
                        datoValido = litrosTramo > 0;
                        
                        if (datoValido)
                        {
                            sumaLitros += litrosTramo;
                        }
                        else 
                        {
                            Console.Write("Error: El valor debe ser mayor " +
                                "que 0. Introdúcelo de nuevo: ");
                        }
                    }
                    catch (FormatException)
                    {
                        Console.Write("Error: Entrada no válida. " +
                            "Introduce un número real: ");
                        datoValido = false;
                    }
                } 
                while (!datoValido);
            }
            
            Console.Write("\nIntroduce el precio del litro de " +
                "combustible (EUR/L): ");
            do
            {
                try
                {
                    precioLitro = Convert.ToSingle(Console.ReadLine());
                    datoValido = precioLitro >= 0.5f && precioLitro <= 3.0f;
                    
                    if (!datoValido)
                    {
                        Console.Write("Precio incorrecto, " +
                            "introdúcelo de nuevo: ");
                    }
                }
                catch (FormatException)
                {
                    Console.Write("Formato no válido. " +
                        "Introdúcelo de nuevo: ");
                    datoValido = false;
                }
            }
            while (!datoValido);
            
            consumoMedio = (sumaLitros / sumaKm) * 100;
            costeTotal = sumaLitros * precioLitro;
            eficiente = consumoMedio < 6;
            
            Console.WriteLine(
                "\n================ RESUMEN DEL VIAJE ================");
            Console.WriteLine("Distancia total: {0} km",
                sumaKm.ToString("N2"));
            Console.WriteLine("Combustible total: {0} L",
                sumaLitros.ToString("N2"));
            Console.WriteLine("Consumo medio: {0} L/100km",
                consumoMedio.ToString("N2"));
            Console.WriteLine("Coste total del viaje: {0} EUR",
                costeTotal.ToString("N2"));
            
            if (eficiente)
            {
                Console.WriteLine("¿Vehículo eficiente?: SI");
            }
            else
            {
                Console.WriteLine("¿Vehículo eficiente?: NO");
            }
        }
    }
}
