using System;
using System.Globalization;

class bee1009 {
    
    static void Main(string[] args) {
        string nomeVendedor = Console.ReadLine();
        double salarioFixo = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double totalVendas = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double total = (totalVendas * 0.15) + salarioFixo;

        Console.WriteLine("TOTAL = R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
    }
}
