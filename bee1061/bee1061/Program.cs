using System;

class bee1061
{
    static void Main(string[] args)
    {
        string[] vet1 = Console.ReadLine().Split(' ');
        int diaInicio = int.Parse(vet1[1]);

        string[] t1 = Console.ReadLine().Split(':');
        int h1 = int.Parse(t1[0]);
        int m1 = int.Parse(t1[1]);
        int s1 = int.Parse(t1[2]);

        string[] vet2 = Console.ReadLine().Split(' ');
        int diaFim = int.Parse(vet2[1]);

        string[] t2 = Console.ReadLine().Split(':');
        int h2 = int.Parse(t2[0]);
        int m2 = int.Parse(t2[1]);
        int s2 = int.Parse(t2[2]);

        int inicio = s1 + m1 * 60 + h1 * 3600 + diaInicio * 86400;
        int fim = s2 + m2 * 60 + h2 * 3600 + diaFim * 86400;

        int duracao = fim - inicio;

        int dias = duracao / 86400;
        duracao %= 86400;

        int horas = duracao / 3600;
        duracao %= 3600;

        int minutos = duracao / 60;
        int segundos = duracao % 60;

        Console.WriteLine(dias + " dia(s)");
        Console.WriteLine(horas + " hora(s)");
        Console.WriteLine(minutos + " minuto(s)");
        Console.WriteLine(segundos + " segundo(s)");
    }
}