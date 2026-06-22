using System;

class Program
{
    static void Main()
    {
        // Solicita o nome
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine();

        // Solicita o sobrenome
        Console.Write("Digite seu sobrenome: ");
        string sobrenome = Console.ReadLine();

        // Concatena e exibe o nome completo
        string nomeCompleto = nome + " " + sobrenome;
        Console.WriteLine($"Nome completo: {nomeCompleto}");
    }
}
