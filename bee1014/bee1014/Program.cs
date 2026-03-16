using System;
using System.Globalization;

class bee1014 { 
    
    static void Main(string[] args) {
        int distancia = int.Parse(Console.ReadLine());
        double combustivelGasto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double media = distancia / combustivelGasto;

        Console.WriteLine(media.ToString("F3", CultureInfo.InvariantCulture) + " km/l");
    }
}
