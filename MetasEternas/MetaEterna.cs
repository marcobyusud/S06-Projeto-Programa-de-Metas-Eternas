public class MetaEterna : Meta
{
    private int _registros;
    private DateTime _ultimoRegistro;

    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _registros = 0;
        _ultimoRegistro = DateTime.MinValue;
    }

    public override int RegistrarEvento()
    {
        DateTime hoje = DateTime.Today;
        int ganhos = _pontos;

        if (_ultimoRegistro == DateTime.MinValue)
        {
            _registros = 1;
        }
        else if (_ultimoRegistro == hoje)
        {
            // Um novo dia é necessário para aumentar a sequência.
        }
        else if (_ultimoRegistro == hoje.AddDays(-1))
        {
            _registros++;
        }
        else
        {
            _registros = 1;
        }

        if (_registros > 0 && _registros % 5 == 0)
        {
            ganhos += 250;
        }

        _ultimoRegistro = hoje;
        return ganhos;
    }

    public override bool EstaConcluida() => false;

    public override string ObterDetalhesEmTexto()
    {
        string sequencia = _ultimoRegistro == DateTime.MinValue
            ? ""
            : $" - sequência: {_registros}";
        return $"[ ] {_nome} ({_descricao}){sequencia}";
    }

    public override string ObterRepresentacaoEmTexto()
        => $"MetaEterna:{_nome}|{_descricao}|{_pontos}|{_registros}|{_ultimoRegistro:yyyy-MM-dd}";

    public static MetaEterna Criar(string dados)
    {
        string[] partes = dados.Split('|');
        MetaEterna meta = new(partes[0], partes[1], int.Parse(partes[2]));
        meta._registros = int.Parse(partes[3]);
        if (DateTime.TryParseExact(partes[4], "yyyy-MM-dd",
                null, System.Globalization.DateTimeStyles.None, out DateTime data))
        {
            meta._ultimoRegistro = data;
        }
        return meta;
    }
}
