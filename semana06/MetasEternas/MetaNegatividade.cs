using System;

public class MetaNegatividade : Meta
{
    public MetaNegatividade(string nome, string descricao, int pontos)
        : base(nome, descricao, -Math.Abs(pontos))
    {
    }

    public override void RegistrarEvento()
    {
        // Tal como na MetaEterna, o estado não muda para concluído;
        // os pontos negativos são aplicados pelo GerenciadorDeMetas.
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"[!] {_nome} ({_descricao}) -- Penalização: {_pontos} pontos";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaNegatividade:{_nome},{_descricao},{_pontos}";
    }
}