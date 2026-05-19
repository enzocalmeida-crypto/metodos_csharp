/*
Uma escola deseja criar um pequeno programa para calcular a média final de um aluno. 
O sistema deve receber o nome do aluno e três notas. Ao final, deve exibir a média e 
informar se o aluno foi aprovado, ficou em recuperação ou foi reprovado.

Código iniciado, o método LerNota ( ) é chamado, ele leva a string como mensagem Nota 1:; Nota 2: ...

using System;

class Program
{
    static void Main()
    {
        ExecutarSistema();
    }

    static string LerNomeAluno()
    {
        Console.Write("Nome do aluno: ");
        return Console.ReadLine()!;
    }

    static double LerNota(string mensagem)
    {
        Console.Write(mensagem);
        double nota = double.Parse(Console.ReadLine()!);
        return nota;
    }

    static double CalcularMedia(double n1, double n2, double n3)
    {
        return (n1 + n2 + n3) / 3.0;
    }

    static string VerificarSituacao(double media)
    {
        if (media >= 7.0)
        {
            return "Aprovado";
        }
        else if (media >= 5.0)
        {
            return "Recuperação";
        }
        else
        {
            return "Reprovado";
        }
    }

    static void ExibirResultado(string nome, double media, string situacao)
    {
        Console.WriteLine("\n--- Resultado Final ---");
        Console.WriteLine($"Aluno: {nome}");
        Console.WriteLine($"Média: {media:F2}");
        Console.WriteLine($"Situação: {situacao}");
    }

    static void ExecutarSistema()
    {
        string nome = LerNomeAluno();
        double nota1 = LerNota("Nota 1: ");
        double nota2 = LerNota("Nota 2: ");
        double nota3 = LerNota("Nota 3: ");
        
        double media = CalcularMedia(nota1, nota2, nota3);
        string situacao = VerificarSituacao(media);
        
        ExibirResultado(nome, media, situacao);
    }
}
*/
