using System;
using System.Globalization;

class bee1045
{
    static void Main(string[] args)
    {
        string[] vet = Console.ReadLine().Split();

        double A = double.Parse(vet[0], CultureInfo.InvariantCulture);
        double B = double.Parse(vet[1], CultureInfo.InvariantCulture);
        double C = double.Parse(vet[2], CultureInfo.InvariantCulture);

        // ordenar A >= B >= C
        if (A < B) { double t = A; A = B; B = t; }
        if (A < C) { double t = A; A = C; C = t; }
        if (B < C) { double t = B; B = C; C = t; }

        if (A >= B + C)
        {
            Console.WriteLine("NAO FORMA TRIANGULO");
        }
        else
        {
            double A2 = A * A;
            double soma = B * B + C * C;

            if (Math.Abs(A2 - soma) < 0.0001)
                Console.WriteLine("TRIANGULO RETANGULO");

            if (A2 > soma)
                Console.WriteLine("TRIANGULO OBTUSANGULO");

            if (A2 < soma)
                Console.WriteLine("TRIANGULO ACUTANGULO");

            if (A == B && B == C)
                Console.WriteLine("TRIANGULO EQUILATERO");

            else if (A == B || A == C || B == C)
                Console.WriteLine("TRIANGULO ISOSCELES");
        }
    }
}