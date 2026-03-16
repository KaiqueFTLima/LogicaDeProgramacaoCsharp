using System;

class ExercicioProposto5 { 
    
    static void Main(string[] args) {
        int a;
        int b;
        int c;

        string[] vet = Console.ReadLine().Split();
        a = int.Parse(vet[0]);
        b = int.Parse(vet[1]);
        c = int.Parse(vet[2]);

        if (a <= b && a <= c) {
            Console.WriteLine("MENOR = " + a);
        }
        else if (b <= a && b <= c) {
            Console.WriteLine("MENOR = " + b);
        }
        else {
            Console.WriteLine("MENOR = " + c);
        }
    }
}