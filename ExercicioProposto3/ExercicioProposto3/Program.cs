using System;
using System.Globalization;

class ExercicioProposto3 { 
    
    static void Main(string[] args) {
        string nome1;
        int idade1;

        string[] vet1 = Console.ReadLine().Split();
        nome1 = vet1[0];
        idade1 = int.Parse(vet1[1]);

        string nome2;
        int idade2;

        string[] vet2 = Console.ReadLine().Split();
        nome2 = vet2[0];
        idade2 = int.Parse(vet2[1]);

        double media = ((double)idade1 + idade2) / 2;

        Console.WriteLine("A idade média de " + nome1 + " e " + nome2 + " é de " + media.ToString("F1", CultureInfo.InvariantCulture) + " anos ");
    }
}