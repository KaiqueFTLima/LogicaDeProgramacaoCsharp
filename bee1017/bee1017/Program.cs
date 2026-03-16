using System;
using System.Globalization;

class bee1017 { 
    
    static void Main(string[] args) {

        int horas = int.Parse(Console.ReadLine());
        int km = int.Parse(Console.ReadLine());

        double qtdLitros = ( (double) horas * km) / 12;

        Console.WriteLine(qtdLitros.ToString("F3", CultureInfo.InvariantCulture));
    }
}
