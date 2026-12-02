/*
 * Programa que lee un mapa bidimensional cargado con valores
 * enteros que representan un escenario de un videojuego y busca zonas
 * de simetría 3x3 
 */
 
using System;

class Practica_3_2
{
    static void Main()
    {
        int filas, columnas;
        bool simetria = false;
        
        Console.Write("Número de filas: ");
        filas = Convert.ToInt32(Console.ReadLine());

        Console.Write("Número de columnas: ");
        columnas = Convert.ToInt32(Console.ReadLine());

        if (filas < 3 || columnas < 3)
        {
            Console.WriteLine("El tamaño mínimo de la matriz debe ser 3 x 3.");
        }
        else
        {
            int[,] mapa = new int[filas, columnas];
            Console.WriteLine("Escribe los valores de la matriz:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write("Fila {0}, Columna {1}: ", i + 1, j + 1);
                    mapa[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine();

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write("{0}  ", mapa[i, j]);
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            for (int i = 1; i < filas - 1; i++)
            {
                for (int j = 1; j < columnas - 1; j++)
                {
                    bool esSimetrica = (mapa[i - 1, j - 1] == 
                        mapa[i - 1, j + 1]) && (mapa[i, j - 1] == 
                        mapa[i, j + 1]) && (mapa[i + 1, j - 1] == 
                        mapa[i + 1, j + 1]);

                    if (esSimetrica)
                    {
                        Console.WriteLine("Se ha encontrado simetría" +
                            " centrada en casilla ({0},{1})", i + 1, j + 1);
                        simetria = true;
                    }
                }
            }

            if (!simetria)
            {
                Console.WriteLine("No hay regiones simétricas de 3x3");
            }
        }
    }
}
