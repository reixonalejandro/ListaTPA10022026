using System;

class Program
{
    static void Main()
    {
        int numero;
        int pares = 0;
        int impares = 0;
        int positivos = 0;
        int negativos = 0;
        string resposta = "N";

        while (resposta != "S")
        {
            Console.Write("Digite um número inteiro: ");
            numero = int.Parse(Console.ReadLine());

            if (numero % 2 == 0)
                pares++;
            else
                impares++;

            if (numero > 0)
                positivos++;
            else if (numero < 0)
                negativos++;

            Console.Write("Deseja encerrar o programa? (S/N): ");
            resposta = Console.ReadLine().ToUpper();
        }

        Console.WriteLine("\nResultado final:");
        Console.WriteLine("Números pares: " + pares);
        Console.WriteLine("Números ímpares: " + impares);
        Console.WriteLine("Números positivos: " + positivos);
        Console.WriteLine("Números negativos: " + negativos);
    }
}
