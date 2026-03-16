using System;

class bee1020 { 
    
    static void Main(string[] args) {
        int N = int.Parse(Console.ReadLine());

        int anos = N / 365;
        int resto = N % 365;

        int meses = resto / 30;
        resto = resto % 30;

        int dias = resto;

        Console.WriteLine(anos + " ano(s)");
        Console.WriteLine(meses + " mes(es)");
        Console.WriteLine(dias + " dia(s)");
    }
}
