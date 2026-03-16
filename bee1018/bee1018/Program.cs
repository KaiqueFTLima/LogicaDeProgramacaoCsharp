using System;

class bee1018 { 
    
    static void Main(string[] args) {
        int n = int.Parse(Console.ReadLine());
        int valor = n;

        int nota100 = valor / 100;
        valor = valor % 100;

        int nota50 = valor / 50;
        valor = valor % 50;

        int nota20 = valor / 20;
        valor = valor % 20;

        int nota10 = valor / 10;
        valor = valor % 10;

        int nota5 = valor / 5;
        valor = valor % 5;

        int nota2 = valor / 2;
        valor = valor % 2;

        int nota1 = valor;


        Console.WriteLine(n);
        Console.WriteLine($"{nota100} nota(s) de R$ 100,00");
        Console.WriteLine($"{nota50} nota(s) de R$ 50,00");
        Console.WriteLine($"{nota20} nota(s) de R$ 20,00");
        Console.WriteLine($"{nota10} nota(s) de R$ 10,00");
        Console.WriteLine($"{nota5} nota(s) de R$ 5,00");
        Console.WriteLine($"{nota2} nota(s) de R$ 2,00");
        Console.WriteLine($"{nota1} nota(s) de R$ 1,00");
    }
}