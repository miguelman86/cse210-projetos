public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;
    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus, int concluidas = 0) : base (nome, descricao, pontos)
    {
        _total = total;
        _bonus = bonus;
        _concluidas = concluidas;
    }
    public override void RegistrarEvento()
    {
        if (_concluidas < _total)
        {
            _concluidas++;
        }
    }
    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }
    public override string ObterDetalhesEmTexto()
    {
        return base.ObterDetalhesEmTexto() + $" -- Concluída {_concluidas}/{_total} vezes";
    }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{_nome},{_descricao},{_pontos},{_total},{_bonus},{_concluidas}";
    }
    public int ObterBonus()
    {
        return _bonus;
    }
}