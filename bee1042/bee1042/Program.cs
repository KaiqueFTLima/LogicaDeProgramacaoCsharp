using System;

class bee1042
{
    static void Main(string[] args)
    {
        string[] vet = Console.ReadLine().Split();

        int a = int.Parse(vet[0]);
        int b = int.Parse(vet[1]);
        int c = int.Parse(vet[2]);

        int[] numeros = { a, b, c };

        Array.Sort(numeros);

        Console.WriteLine(numeros[0]);
        Console.WriteLine(numeros[1]);
        Console.WriteLine(numeros[2]);

        Console.WriteLine();
        
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
    }
}