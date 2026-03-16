using System;
using System.Globalization;

class bee1008 {
    
    static void Main(string[] args) {
        int numeroFuncionario = int.Parse(Console.ReadLine());
        int horasTrabalhadas = int.Parse(Console.ReadLine());
        double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double salarioTotal = salario * (double)horasTrabalhadas;

        Console.WriteLine("NUMBER = " + numeroFuncionario);
        Console.WriteLine("SALARY = U$ " + salarioTotal.ToString("F2", CultureInfo.InvariantCulture));
    }
}
