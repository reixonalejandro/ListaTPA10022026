using System;

class Program
{
    static void Main()
    {
        double nota;
        double soma = 0;
        int contador = 0;

        while (contador < 10)
        {
            Console.Write("Digite a nota " + (contador + 1) + ": ");
            nota = double.Parse(Console.ReadLine());

            if (nota >= 0 && nota <= 10)
            {
                soma = soma + nota;
                contador++;
            }
            else
            {
                Console.WriteLine("Nota inválida! Digite um valor entre 0 e 10.");
            }
        }

        double media = soma / 10;
        Console.WriteLine("A média das notas é: " + media);
    }
}
