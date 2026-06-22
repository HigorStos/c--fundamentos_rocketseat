using System;

class Program
{
    static void Main()
    {
        // Obtém a data e hora atual
        DateTime agora = DateTime.Now;

        // Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos)
        Console.WriteLine($"Formato completo: {agora:dddd, dd 'de' MMMM 'de' yyyy HH:mm:ss}");

        // Apenas data no formato "01/03/2024"
        Console.WriteLine($"Apenas data: {agora:dd/MM/yyyy}");

        // Apenas a hora no formato de 24 horas
        Console.WriteLine($"Apenas hora (24h): {agora:HH:mm:ss}");

        // Data com mês por extenso
        Console.WriteLine($"Data com mês por extenso: {agora:dd 'de' MMMM 'de' yyyy}");
    }
}
