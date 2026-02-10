using System;

class Program
{
    static void Main()
    {
        int dia1, mes1;
        int dia2, mes2;

        Console.WriteLine("Usuário 1");
        Console.Write("Digite o dia do aniversário: ");
        dia1 = int.Parse(Console.ReadLine());
        Console.Write("Digite o mês do aniversário: ");
        mes1 = int.Parse(Console.ReadLine());

        Console.WriteLine("\nUsuário 2");
        Console.Write("Digite o dia do aniversário: ");
        dia2 = int.Parse(Console.ReadLine());
        Console.Write("Digite o mês do aniversário: ");
        mes2 = int.Parse(Console.ReadLine());

        if (mes1 < mes2 || (mes1 == mes2 && dia1 < dia2))
        {
            Console.WriteLine("\nO Usuário 1 faz aniversário primeiro.");
        }
        else if (mes2 < mes1 || (mes2 == mes1 && dia2 < dia1))
        {
            Console.WriteLine("\nO Usuário 2 faz aniversário primeiro.");
        }
        else
        {
            Console.WriteLine("\nOs dois fazem aniversário no mesmo dia.");
        }
    }
}
