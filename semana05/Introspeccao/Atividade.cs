using System;
using System.Collections.Generic;
using System.Threading;

public class Atividade
{
    private string _nome;
    private string _descricao;
    protected int _duracao;
    private static readonly Random _aleatorioBase = new Random();

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void ExibirMensagemInicial()
    {
        Console.WriteLine($"Bem-vindo a {_nome}.");
        Console.WriteLine();
        Console.WriteLine($"{_descricao}");
        Console.WriteLine();

        Console.Write("Por quantos segundos você gostaria que sua sessão durasse? ");
        string entrada = Console.ReadLine();
        _duracao = int.Parse(entrada);

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirProgresso(3);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Você fez um bom trabalho!");
        ExibirProgresso(3);
        Console.WriteLine();
        Console.WriteLine($"Você concluiu mais {_duracao} segundos da {_nome}");
        ExibirProgresso(3);
    }

    public void ExibirProgresso(int segundos)
    {
        List<string> frames = new List<string> { "|", "/", "-", "\\" };
        DateTime horaFinal = DateTime.Now.AddSeconds(segundos);
        int indice = 0;

        while (DateTime.Now < horaFinal)
        {
            string frameAtual = frames[indice % frames.Count];
            Console.Write(frameAtual);
            Thread.Sleep(250);
            Console.Write("\b \b");
            indice++;
        }
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i >= 1; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);

            // Apaga todos os dígitos do número atual (ex.: 10 tem 2 caracteres)
            int digitos = i.ToString().Length;
            for (int d = 0; d < digitos; d++)
            {
                Console.Write("\b \b");
            }
        }
    }

    protected string SortearSemRepeticao(List<string> itensOriginais, List<string> itensDisponiveis)
    {
        if (itensOriginais == null || itensOriginais.Count == 0)
        {
            return string.Empty;
        }

        if (itensDisponiveis.Count == 0)
        {
            itensDisponiveis.AddRange(itensOriginais);
        }

        int indice = _aleatorioBase.Next(itensDisponiveis.Count);
        string selecionado = itensDisponiveis[indice];
        itensDisponiveis.RemoveAt(indice);
        return selecionado;
    }
}