/* 
using System;

class Program
{
    static void Main()
    {
        string cliente = LerNomeCliente();

        double valorCompra = LerValorCompra();

        double desconto = CalcularDesconto(valorCompra);

        double valorFinal = CalcularValorFinal(valorCompra, desconto);

        ExibirResumo(cliente, valorCompra, desconto, valorFinal);
    }

    static string LerNomeCliente()
    {
        Console.Write("Digite o nome do cliente: ");
        return Console.ReadLine()!;
    }

    static double LerValorCompra()
    {
        Console.Write("Digite o valor da compra: ");
        return double.Parse(Console.ReadLine()!);
    }

    static double CalcularDesconto(double valorCompra)
    {
        if (valorCompra >= 200)
        {
            return valorCompra * 0.15;
        }
        else
        {
            return valorCompra * 0.05;
        }
    }

    static double CalcularValorFinal(double valorCompra, double desconto)
    {
        return valorCompra - desconto;
    }

    static void ExibirResumo(string cliente, double valorCompra, double desconto, double valorFinal)
    {
        Console.WriteLine("\n=== RESUMO DA COMPRA ===");
        Console.WriteLine($"Cliente: {cliente}");
        Console.WriteLine($"Valor da compra: R$ {valorCompra:F2}");
        Console.WriteLine($"Desconto: R$ {desconto:F2}");
        Console.WriteLine($"Valor final: R$ {valorFinal:F2}");
    }
}
*/