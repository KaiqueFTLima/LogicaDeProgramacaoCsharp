using System;

class bee1021
{
    static void Main(string[] args)
    {
        double valor = double.Parse(Console.ReadLine());
        int centavos = (int)Math.Round(valor * 100);

        Console.WriteLine("NOTAS:");

        int nota100 = centavos / 10000;
        centavos %= 10000;

        int nota50 = centavos / 5000;
        centavos %= 5000;

        int nota20 = centavos / 2000;
        centavos %= 2000;

        int nota10 = centavos / 1000;
        centavos %= 1000;

        int nota5 = centavos / 500;
        centavos %= 500;

        int nota2 = centavos / 200;
        centavos %= 200;

        Console.WriteLine($"{nota100} nota(s) de R$ 100.00");
        Console.WriteLine($"{nota50} nota(s) de R$ 50.00");
        Console.WriteLine($"{nota20} nota(s) de R$ 20.00");
        Console.WriteLine($"{nota10} nota(s) de R$ 10.00");
        Console.WriteLine($"{nota5} nota(s) de R$ 5.00");
        Console.WriteLine($"{nota2} nota(s) de R$ 2.00");

        Console.WriteLine("MOEDAS:");

        int moeda1 = centavos / 100;
        centavos %= 100;

        int moeda50 = centavos / 50;
        centavos %= 50;

        int moeda25 = centavos / 25;
        centavos %= 25;

        int moeda10 = centavos / 10;
        centavos %= 10;

        int moeda5 = centavos / 5;
        centavos %= 5;

        int moeda1cent = centavos;

        Console.WriteLine($"{moeda1} moeda(s) de R$ 1.00");
        Console.WriteLine($"{moeda50} moeda(s) de R$ 0.50");
        Console.WriteLine($"{moeda25} moeda(s) de R$ 0.25");
        Console.WriteLine($"{moeda10} moeda(s) de R$ 0.10");
        Console.WriteLine($"{moeda5} moeda(s) de R$ 0.05");
        Console.WriteLine($"{moeda1cent} moeda(s) de R$ 0.01");
    }
}