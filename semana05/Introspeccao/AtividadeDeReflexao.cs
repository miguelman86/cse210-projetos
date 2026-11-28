using System;
using System.Collections.Generic;

public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes;
    private List<string> _reflexoesDisponiveis;
    private List<string> _perguntas;
    private List<string> _perguntasDisponiveis;

    public AtividadeDeReflexao()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida."
        )
    {
        _reflexoes = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência que se aplica a outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };

        _reflexoesDisponiveis = new List<string>(_reflexoes);
        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        string mensagemEscolhida = ObterMensagemAleatoria();
        Console.WriteLine("Considere a seguinte mensagem:");
        Console.WriteLine();
        Console.WriteLine($" --- {mensagemEscolhida} ---");
        Console.WriteLine();
        Console.WriteLine("Quando tiver algo em mente, pressione Enter para continuar.");
        Console.ReadLine();

        Console.WriteLine("Agora reflita sobre cada uma das perguntas seguintes relacionadas a esta experiência.");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.Clear();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            string perguntaAtual = ObterPerguntaAleatoria();
            Console.Write($"> {perguntaAtual} ");

            double segundosRestantes = (horaFinal - DateTime.Now).TotalSeconds;
            int tempoSpinner = (int)Math.Min(6, Math.Ceiling(segundosRestantes));

            if (tempoSpinner > 0)
            {
                ExibirProgresso(tempoSpinner);
            }

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }

    private string ObterMensagemAleatoria()
    {
        return SortearSemRepeticao(_reflexoes, _reflexoesDisponiveis);
    }

    private string ObterPerguntaAleatoria()
    {
        return SortearSemRepeticao(_perguntas, _perguntasDisponiveis);
    }
}