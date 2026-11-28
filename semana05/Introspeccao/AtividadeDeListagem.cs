using System;
using System.Collections.Generic;

public class AtividadeDeListagem : Atividade
{
    private int _contador;
    private List<string> _perguntas;
    private List<string> _perguntasDisponiveis;

    public AtividadeDeListagem()
        : base(
            "Atividade de Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
        _contador = 0;

        _perguntas = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu o Espírito Santo neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };

        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        _contador = 0;

        ExibirMensagemInicial();

        string mensagemEscolhida = ObterMensagemAleatoria();
        Console.WriteLine("Liste o máximo de respostas que conseguir para a seguinte mensagem:");
        Console.WriteLine();
        Console.WriteLine($" --- {mensagemEscolhida} ---");
        Console.WriteLine();
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.WriteLine();
        Console.WriteLine("Comece a digitar os itens agora (pressione Enter após cada item):");

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.Write("> ");
            string item = Console.ReadLine() ?? "";

            if (DateTime.Now >= horaFinal)
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(item))
            {
                _contador++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Listou {_contador} itens!");

        ExibirMensagemFinal();
    }

    private string ObterMensagemAleatoria()
    {
        return SortearSemRepeticao(_perguntas, _perguntasDisponiveis);
    }
}