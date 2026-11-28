using System;

public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");
            int segundosInspirar = Math.Min(4, (int)Math.Ceiling((horaFinal - DateTime.Now).TotalSeconds));
            if (segundosInspirar > 0)
            {
                ExibirContagemRegressiva(segundosInspirar);
            }
            Console.WriteLine();

            if (DateTime.Now >= horaFinal)
            {
                break;
            }

            Console.Write("Expire... ");
            int segundosExpirar = Math.Min(6, (int)Math.Ceiling((horaFinal - DateTime.Now).TotalSeconds));
            if (segundosExpirar > 0)
            {
                ExibirContagemRegressiva(segundosExpirar);
            }
            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}