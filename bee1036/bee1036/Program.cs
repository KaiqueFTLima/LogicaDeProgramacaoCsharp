using System;
using System.Globalization;

class bee1036 { 
    
    static void Main(string[] args) {
        double a;
        double b;
        double c;

        string[] vet = Console.ReadLine().Split();
        a = double.Parse(vet[0], CultureInfo.InvariantCulture);
        b = double.Parse(vet[1], CultureInfo.InvariantCulture);
        c = double.Parse(vet[2], CultureInfo.InvariantCulture);

        double delta = Math.Pow(b, 2) - 4 * a * c;
        double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
        double x2 = ((-b - Math.Sqrt(delta)) / (2 * a));

        if (a <= 0 || delta <= 0) {
            Console.WriteLine("Impossivel calcular");
        }
        else {
            Console.WriteLine("R1 = " + x1.ToString("F5", CultureInfo.InvariantCulture));
            Console.WriteLine("R2 = " + x2.ToString("F5", CultureInfo.InvariantCulture));
        }
    }
}