/* Programa que le pide al usuario una altura y dos caracteres para dibujar un
 * triángulo invertido. El primer caracter será el contorno del triángulo
 * y el segundo el relleno. */

using System;

class Ejercicio
{
    static void Main()
    {
        int altura = 0;
        char contorno, relleno;
        
        Console.WriteLine("Escribe la altura: ");
        
        do
        {
            try
            {
                altura = Convert.ToInt32(Console.ReadLine());
                if (altura < 3)
                {
                    Console.Write("Error: La altura debe ser "
                        + "mayor o igual que 3: ");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error: El valor debe ser " +
                    "un número entero.");
            }
        }
        
        while(altura < 3);
        
        Console.WriteLine("Escribe el carácter del contorno: ");
        contorno = Convert.ToChar(Console.ReadLine());
        Console.WriteLine("Escribe el carácter del relleno: ");
        relleno = Convert.ToChar(Console.ReadLine());
        
        for (int primeraFila = 1; primeraFila <= altura * 2; primeraFila++)
        {
            Console.Write(contorno);
        }
        Console.WriteLine();
        
        for (int filaTriangulo = 1; filaTriangulo <= altura - 1;
            filaTriangulo++)
        {
            for (int espaciosIzq = 1; espaciosIzq <= filaTriangulo;
                espaciosIzq++)
            {
                Console.Write(' ');
            }
            
            Console.Write(contorno);
            
            for (int charRelleno = 1;
                charRelleno <= 2 * (altura - filaTriangulo - 1); charRelleno++)
            {
                Console.Write(relleno);
            }
            
            Console.Write(contorno);
            Console.WriteLine();
        }
    }
}
