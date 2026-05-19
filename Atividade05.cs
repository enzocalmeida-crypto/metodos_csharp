/*
using System;

class Program
{
    static void Main()
    {
        Menu();
    }

    static void Menu()
    {
        string continuar = "s";

        while (continuar == "s" || continuar == "S")
        {
            Console.Clear();

            Console.WriteLine("=== CALCULADORA ===");
            Console.WriteLine("+ Soma");
            Console.WriteLine("- Subtração");
            Console.WriteLine("* Multiplicação");
            Console.WriteLine("/ Divisão");

            string opcao = LerOpcao();

            double numero1 = LerNumero("Digite o primeiro número: ");
            double numero2 = LerNumero("Digite o segundo número: ");

            double resultado = Calcular(opcao, numero1, numero2);

            ExibirResultado(opcao, resultado);

            continuar = LerContinuacao();
        }

        Console.WriteLine("Fim de programa!!");
    }

    static string LerOpcao()
    {
        Console.Write("Escolha uma opção: ");
        return Console.ReadLine()!;
    }

    static double LerNumero(string mensagem)
    {
        Console.Write(mensagem);
        return double.Parse(Console.ReadLine()!);
    }

    static double Calcular(string opcao, double numero1, double numero2)
    {
        if (opcao == "+")
        {
            return numero1 + numero2;
        }
        else if (opcao == "-")
        {
            return numero1 - numero2;
        }
        else if (opcao == "*")
        {
            return numero1 * numero2;
        }
        else if (opcao == "/")
        {
            return numero1 / numero2;
        }
        else
        {
            return 0;
        }
    }

    static void ExibirResultado(string opcao, double resultado)
    {
        if (opcao == "+")
        {
            Console.WriteLine($"Resultado da soma: {resultado}");
        }
        else if (opcao == "-")
        {
            Console.WriteLine($"Resultado da subtração: {resultado}");
        }
        else if (opcao == "*")
        {
            Console.WriteLine($"Resultado da multiplicação: {resultado}");
        }
        else if (opcao == "/")
        {
            Console.WriteLine($"Resultado da divisão: {resultado}");
        }
        else
        {
            Console.WriteLine("Opção inválida.");
        }
    }

    static string LerContinuacao()
    {
        Console.WriteLine();
        Console.Write("Deseja fazer outro cálculo? (s/n): ");
        return Console.ReadLine()!;
    }
}
*/
