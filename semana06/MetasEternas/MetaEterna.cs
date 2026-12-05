public class MetaEterna : Meta
{
    public MetaEterna(string nome, string descricao, int pontos) : base(nome, descricao, pontos)
    {

    }
    public override void RegistrarEvento()
    {
        // A meta eterna nunca muda de estado, então não há nada para fazer aqui, os pontos são somados pelo gerenciador
    }
    public override bool EstaConcluida()
    {
        return false;
    }
    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaEterna:{_nome},{_descricao},{_pontos}";
    }
}