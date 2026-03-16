using System;
using System.Globalization;

class ExercicioProposto4 { 
    
    static void Main(string[] args) {
        double nota1;
        double nota2;

        string[] vet = Console.ReadLine().Split();

        nota1 = double.Parse(vet[0], CultureInfo.InvariantCulture);
        nota2 = double.Parse(vet[1], CultureInfo.InvariantCulture);

        double notaFinal = nota1 + nota2;

        if (notaFinal >= 60.0) {
            Console.WriteLine("NOTA FINAL = " + notaFinal.ToString("F1", CultureInfo.InvariantCulture));
        }
        else {
            Console.WriteLine("NOTA FINAL = " + notaFinal.ToString("F1", CultureInfo.InvariantCulture));
            Console.WriteLine("REPROVADO");
        }
    }
}