using System;

class Program
{
    static void Main()
    {
        double salario, novoSalario = 0, diferenca;
        int codigo;
        string cargo = "";

        Console.Write("Digite o salário do funcionário: ");
        salario = double.Parse(Console.ReadLine());

        Console.Write("Digite o código do cargo: ");
        codigo = int.Parse(Console.ReadLine());

        if (codigo == 101)
        {
            cargo = "Administrador";
            novoSalario = salario + (salario * 0.80);
        }
        else if (codigo == 102)
        {
            cargo = "Engenheiro";
            novoSalario = salario + (salario * 0.65);
        }
        else if (codigo == 103)
        {
            cargo = "Médico";
            novoSalario = salario + (salario * 0.60);
        }
        else if (codigo == 104)
        {
            cargo = "Outro cargo";
            novoSalario = salario + (salario * 0.55);
        }

        diferenca = novoSalario - salario;

        Console.WriteLine("\nCargo: " + cargo);
        Console.WriteLine("Salário antigo: R$ " + salario);
        Console.WriteLine("Novo salário: R$ " + novoSalario);
        Console.WriteLine("Diferença: R$ " + diferenca);
    }
}
