using System;

class Program
{
    static void Main()
    {
        string resposta = "N";

        while (resposta != "S")
        {
            int horas;
            double salarioNormal;
            double salarioExcedente;
            double salarioTotal;

            Console.Write("Digite o número de horas trabalhadas: ");
            horas = int.Parse(Console.ReadLine());

            if (horas > 50)
            {
                salarioNormal = 50 * 10;
                salarioExcedente = (horas - 50) * 20;
            }
            else
            {
                salarioNormal = horas * 10;
                salarioExcedente = 0;
            }

            salarioTotal = salarioNormal + salarioExcedente;

            Console.WriteLine("Salário normal: R$ " + salarioNormal);
            Console.WriteLine("Salário excedente: R$ " + salarioExcedente);
            Console.WriteLine("Salário total: R$ " + salarioTotal);

            Console.Write("\nDeseja encerrar o programa? (S/N): ");
            resposta = Console.ReadLine().ToUpper();
            Console.WriteLine();
        }
    }
}
