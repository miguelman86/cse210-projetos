public class MetaSimples : Meta
{
    private bool _estaConcluida;
    public MetaSimples(string nome, string descricao, int pontos, bool estaConcluida = false) : base(nome, descricao, pontos)
    {
        _estaConcluida = estaConcluida;
    }
    public override void RegistrarEvento()
    {
        if (_estaConcluida == false)
        {
            _estaConcluida = true;
        }
    }
    public override bool EstaConcluida()
    {
        return _estaConcluida;
    }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{_nome},{_descricao},{_pontos},{_estaConcluida}";
    }
}