public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private readonly int _total;
    private readonly int _bonus;

    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus)
        : base(nome, descricao, pontos)
    {
        _concluidas = 0;
        _total = total;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida()) return 0;
        _concluidas++;
        int ganhos = _pontos;
        if (EstaConcluida()) ganhos += _bonus;
        return ganhos;
    }

    public override bool EstaConcluida() => _concluidas >= _total;

    public override string ObterDetalhesEmTexto()
    {
        string marca = EstaConcluida() ? "[X]" : "[ ]";
        return $"{marca} {_nome} ({_descricao}) - Concluída {_concluidas}/{_total} vezes";
    }

    public override string ObterRepresentacaoEmTexto()
        => $"MetaDeListaDeTarefas:{_nome}|{_descricao}|{_pontos}|{_concluidas}|{_total}|{_bonus}";

    public static MetaDeListaDeTarefas Criar(string dados)
    {
        string[] partes = dados.Split('|');
        MetaDeListaDeTarefas meta = new(
            partes[0], partes[1], int.Parse(partes[2]),
            int.Parse(partes[4]), int.Parse(partes[5]));
        meta._concluidas = int.Parse(partes[3]);
        return meta;
    }
}
