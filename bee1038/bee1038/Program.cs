using System;
using System.Globalization;

class bee1038 { 
    
    static void Main(string[] args) {

        int codigo;
        int quantidade;
        double total;

        string[] vet = Console.ReadLine().Split();
        codigo = int.Parse(vet[0]);
        quantidade = int.Parse(vet[1]);

        if (codigo == 1) {
            total = 4.0 * quantidade;
            Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if (codigo == 2) {
            total = 4.50 * quantidade;
            Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if (codigo == 3) {
            total = 5.0 * quantidade;
            Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if (codigo == 4) {
            total = 2.0 * quantidade;
            Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
        else if (codigo == 5) {
            total = 1.50 * quantidade;
            Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}