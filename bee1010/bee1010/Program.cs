using System;
using System.Globalization;

class bee1010 {
    
    static void Main(string[] args) {
        int codigoPeca1;
        int numeroDePecas1;
        double valorUnitario1;

        string[] vet1 = Console.ReadLine().Split();
        codigoPeca1 = int.Parse(vet1[0]);
        numeroDePecas1 = int.Parse(vet1[1]);
        valorUnitario1 = double.Parse(vet1[2], CultureInfo.InvariantCulture);

        int codigoPeca2;
        int numeroDePecas2;
        double valorUnitario2;

        string[] vet2 = Console.ReadLine().Split();
        codigoPeca2 = int.Parse(vet2[0]);
        numeroDePecas2 = int.Parse(vet2[1]);
        valorUnitario2 = double.Parse(vet2[2], CultureInfo.InvariantCulture);

        double valorTotalPecas1 = valorUnitario1 * numeroDePecas1;
        double valorTotalPecas2 = valorUnitario2 * numeroDePecas2;

        double totalAPagar = valorTotalPecas1 + valorTotalPecas2;

        Console.WriteLine("VALOR A PAGAR: R$ " + totalAPagar.ToString("F2", CultureInfo.InvariantCulture));

        
    }
}
