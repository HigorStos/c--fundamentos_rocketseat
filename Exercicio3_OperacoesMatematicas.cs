using System;

class Program
{
    static void Main()
    {
        // Solicita os dois números
        Console.Write("Digite o primeiro número: ");
        double numero1 = double.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        double numero2 = double.Parse(Console.ReadLine());

        // Soma
        double soma = numero1 + numero2;
        Console.WriteLine($"Soma: {numero1} + {numero2} = {soma}");

        // Subtração
        double subtracao = numero1 - numero2;
        Console.WriteLine($"Subtração: {numero1} - {numero2} = {subtracao}");

        // Multiplicação
        double multiplicacao = numero1 * numero2;
        Console.WriteLine($"Multiplicação: {numero1} * {numero2} = {multiplicacao}");

        // Divisão (com verificação de divisor zero)
        if (numero2 != 0)
        {
            double divisao = numero1 / numero2;
            Console.WriteLine($"Divisão: {numero1} / {numero2} = {divisao}");
        }
        else
        {
            Console.WriteLine("Divisão: Não é possível dividir por zero!");
        }

        // Média
        double media = (numero1 + numero2) / 2;
        Console.WriteLine($"Média: ({numero1} + {numero2}) / 2 = {media}");
    }
}
