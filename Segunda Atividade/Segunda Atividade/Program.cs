using System;

class Program
{
    static void Main()
    {
        int inicio, fim;
        int contador = 0;

        Console.Write("Digite o primeiro número: ");
        inicio = int.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        fim = int.Parse(Console.ReadLine());

        for (int i = inicio; i <= fim; i++)
        {
            if (i % 2 != 0)
            {
                contador++;
            }
        }

        Console.WriteLine("Quantidade de números ímpares: " + contador);
    }
}
