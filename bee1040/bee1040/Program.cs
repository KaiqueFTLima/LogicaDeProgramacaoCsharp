using System;
using System.Globalization;

class bee1040
{
    static void Main(string[] args)
    {
        string[] vet = Console.ReadLine().Split(' ');

        double n1 = double.Parse(vet[0], CultureInfo.InvariantCulture);
        double n2 = double.Parse(vet[1], CultureInfo.InvariantCulture);
        double n3 = double.Parse(vet[2], CultureInfo.InvariantCulture);
        double n4 = double.Parse(vet[3], CultureInfo.InvariantCulture);

        double media = (n1 * 2 + n2 * 3 + n3 * 4 + n4 * 1) / 10.0;
        media = Math.Round(media, 1);

        Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));

        if (media >= 7.0)
        {
            Console.WriteLine("Aluno aprovado.");
        }
        else if (media < 5.0)
        {
            Console.WriteLine("Aluno reprovado.");
        }
        else
        {
            Console.WriteLine("Aluno em exame.");

            double exame = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("Nota do exame: " + exame.ToString("F1", CultureInfo.InvariantCulture));

            double mediaFinal = (media + exame) / 2.0;
            mediaFinal = Math.Round(mediaFinal, 1);

            if (mediaFinal >= 5.0)
            {
                Console.WriteLine("Aluno aprovado.");
            }
            else
            {
                Console.WriteLine("Aluno reprovado.");
            }

            Console.WriteLine("Media final: " + mediaFinal.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}