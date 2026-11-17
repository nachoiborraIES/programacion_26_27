/*
 * Programa que dibuja por pantalla una pirámide invertida
 * con un borde y relleno personalizados.
 * La altura y carácteres se piden al usuario.
 */
 
using System;

public class Practica_2_1
{
    static void Main()
    {
        int altura = 0;
        char borde = ' ', relleno = ' ';
        bool datoValido;
        
        do
        {
            Console.Write("Introduce la altura: ");
            
            try
            {
                altura = Convert.ToInt32(Console.ReadLine());
                
                datoValido = altura >= 3;
                if (!datoValido) 
                {
                    Console.WriteLine("Debe ser mayor o igual que 3");
                }
            }
            catch(FormatException)
            {
                Console.WriteLine("Formato no válido");
                datoValido = false;
            }
        }
        while (!datoValido);
        
        do
        {
            Console.Write("Introduce el carácter para el contorno: ");
            
            try
            {
                borde = Convert.ToChar(Console.ReadLine());
                datoValido = true;
            }
            catch(FormatException)
            {
                Console.WriteLine("Debes introducir un único carácter");
                datoValido = false;
            }
        }
        while (!datoValido);
        
        do
        {
            Console.Write("Introduce el carácter para el relleno: ");
            
            try
            {
                relleno = Convert.ToChar(Console.ReadLine());
                datoValido = true;
            }
            catch(FormatException)
            {
                Console.WriteLine("Debes introducir un único carácter");
                datoValido = false;
            }
        }
        while (!datoValido);
        
        Console.WriteLine();
        
        for(int i = 1; i <= altura; i++)
        {
            for(int j = 1; j < i; j++)
            {
                Console.Write(" ");
            }
            
            if (i == 1)
            {
                for(int j = 1; j <= altura * 2; j++)
                {
                    Console.Write(borde);
                }
            }
            else if (i == altura)
            {
                Console.Write(borde);
                Console.Write(borde);
            }
            else
            {
                Console.Write(borde);
                
                for(int j = 1; j <= (altura - i) * 2; j++)
                {
                    Console.Write(relleno);
                }
                
                Console.Write(borde);
            }
            
            Console.WriteLine();
        }
    }
}
