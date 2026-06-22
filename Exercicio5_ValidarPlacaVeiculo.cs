using System;

class Program
{
    static void Main()
    {
        // Solicita a placa
        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine().ToUpper();

        // Verifica se a placa é válida
        bool placaValida = ValidarPlaca(placa);

        if (placaValida)
        {
            Console.WriteLine("Verdadeiro");
        }
        else
        {
            Console.WriteLine("Falso");
        }
    }

    static bool ValidarPlaca(string placa)
    {
        // Verifica se tem exatamente 7 caracteres
        if (placa.Length != 7)
            return false;

        // Verifica se os 3 primeiros caracteres são letras
        for (int i = 0; i < 3; i++)
        {
            if (!char.IsLetter(placa[i]))
                return false;
        }

        // Verifica se os 4 últimos caracteres são números
        for (int i = 3; i < 7; i++)
        {
            if (!char.IsDigit(placa[i]))
                return false;
        }

        return true;
    }
}
