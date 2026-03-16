using System;

class bee1013 { 

    static void Main(string[] args) {
        int a;
        int b;
        int c;

        string[] vet = Console.ReadLine().Split();

        a = int.Parse(vet[0]);
        b = int.Parse(vet[1]);
        c = int.Parse(vet[2]);

        int maiorAB = (a + b + Math.Abs(a - b)) / 2;
        int maiorAC = (a + c + Math.Abs(a - c)) / 2;

        if (maiorAB > maiorAC) {
            Console.WriteLine(maiorAB + " eh o maior");
        }
        else {
            Console.WriteLine(maiorAC + " eh o maior");
        }

        
    }
}