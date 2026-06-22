using System;

class Program
{
    static void Main()
    {
        // Solicita a entrada de texto
        Console.Write("Digite uma ou mais palavras: ");
        string texto = Console.ReadLine();

        // Conta caracteres ignorando espaços
        int contador = 0;
        foreach (char caractere in texto)
        {
            if (caractere != ' ')
            {
                contador++;
            }
        }

        Console.WriteLine($"Quantidade de caracteres (sem contar espaços): {contador}");
    }
}
