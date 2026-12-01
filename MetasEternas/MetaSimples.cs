public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = false;
    }

    public override int RegistrarEvento()
    {
        if (_estaConcluida) return 0;
        _estaConcluida = true;
        return _pontos;
    }

    public override bool EstaConcluida() => _estaConcluida;

    public override string ObterDetalhesEmTexto()
    {
        string marca = EstaConcluida() ? "[X]" : "[ ]";
        return $"{marca} {_nome} ({_descricao})";
    }

    public override string ObterRepresentacaoEmTexto()
        => $"MetaSimples:{_nome}|{_descricao}|{_pontos}|{_estaConcluida}";

    public static MetaSimples Criar(string dados)
    {
        string[] partes = dados.Split('|');
        MetaSimples meta = new(partes[0], partes[1], int.Parse(partes[2]));
        meta._estaConcluida = bool.Parse(partes[3]);
        return meta;
    }
}
