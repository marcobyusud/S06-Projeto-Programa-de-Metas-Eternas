using System.Globalization;

public class GerenciadorDeMetas
{
    private readonly List<Meta> _metas = new();
    private int _pontos;
    private readonly string _arquivoPadrao = "metas_eternas.txt";

    public void Iniciar()
    {
        bool executando = true;
        while (executando)
        {
            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine($"PONTOS: {_pontos} | NÍVEL: {ObterNivel()}");
            Console.WriteLine("1. Criar meta");
            Console.WriteLine("2. Listar metas");
            Console.WriteLine("3. Registrar evento");
            Console.WriteLine("4. Mostrar pontuação");
            Console.WriteLine("5. Salvar metas");
            Console.WriteLine("6. Carregar metas");
            Console.WriteLine("7. Sair");
            Console.Write("Escolha uma opção: ");

            switch (Console.ReadLine())
            {
                case "1": CriarMeta(); break;
                case "2": ListarDetalhesDasMetas(); break;
                case "3": RegistrarEvento(); break;
                case "4": ExibirPontuacao(); break;
                case "5": SalvarMetas(); break;
                case "6": CarregarMetas(); break;
                case "7": executando = false; break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }

    private void ExibirPontuacao()
    {
        Console.WriteLine($"Pontuação atual: {_pontos} pontos | Nível: {ObterNivel()}");
    }

    private int ObterNivel() => (_pontos / 1000) + 1;

    private void CriarMeta()
    {
        Console.WriteLine("Tipo: 1-Simples  2-Eterna  3-Lista de tarefas");
        Console.Write("Escolha o tipo: ");
        string tipo = Console.ReadLine() ?? "";

        Console.Write("Nome: ");
        string nome = Console.ReadLine()?.Trim() ?? "";
        Console.Write("Descrição: ");
        string descricao = Console.ReadLine()?.Trim() ?? "";
        int pontos = LerInteiro("Pontos por registro: ", 0);

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("O nome não pode ficar vazio.");
            return;
        }

        if (tipo == "1")
        {
            _metas.Add(new MetaSimples(nome, descricao, pontos));
        }
        else if (tipo == "2")
        {
            _metas.Add(new MetaEterna(nome, descricao, pontos));
        }
        else if (tipo == "3")
        {
            int total = LerInteiro("Quantidade necessária: ", 1);
            int bonus = LerInteiro("Bônus ao concluir: ", 0);
            _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
        }
        else
        {
            Console.WriteLine("Tipo inválido.");
            return;
        }

        Console.WriteLine("Meta criada com sucesso.");
    }

    private void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    private void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        ListarDetalhesDasMetas();
        int indice = LerInteiro("Número da meta registrada: ", 1) - 1;
        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return;
        }

        Meta meta = _metas[indice];
        if (meta.EstaConcluida())
        {
            Console.WriteLine("Esta meta já está concluída.");
            return;
        }

        int nivelAntes = ObterNivel();
        int ganhos = meta.RegistrarEvento();
        _pontos += ganhos;
        Console.WriteLine($"Evento registrado! Você ganhou {ganhos} pontos.");

        if (meta.EstaConcluida())
        {
            Console.WriteLine($"Parabéns! Você concluiu a meta: {meta.Nome}");
        }

        int nivelDepois = ObterNivel();
        if (nivelDepois > nivelAntes)
        {
            _pontos += 100;
            Console.WriteLine($"Você subiu para o nível {nivelDepois} e ganhou 100 pontos bônus!");
        }
    }

    public void SalvarMetas()
    {
        List<string> linhas = new() { $"PONTOS:{_pontos}" };
        linhas.AddRange(_metas.Select(meta => meta.ObterRepresentacaoEmTexto()));
        File.WriteAllLines(_arquivoPadrao, linhas);
        Console.WriteLine($"Metas salvas em {_arquivoPadrao}.");
    }

    public void CarregarMetas()
    {
        if (!File.Exists(_arquivoPadrao))
        {
            Console.WriteLine("Nenhum arquivo de metas foi encontrado.");
            return;
        }

        _metas.Clear();
        _pontos = 0;
        string[] linhas = File.ReadAllLines(_arquivoPadrao);
        foreach (string linha in linhas)
        {
            if (linha.StartsWith("PONTOS:", StringComparison.Ordinal))
            {
                int.TryParse(linha["PONTOS:".Length..], out _pontos);
            }
            else if (linha.StartsWith("MetaSimples:", StringComparison.Ordinal))
            {
                _metas.Add(MetaSimples.Criar(linha.Split(':', 2)[1]));
            }
            else if (linha.StartsWith("MetaEterna:", StringComparison.Ordinal))
            {
                _metas.Add(MetaEterna.Criar(linha.Split(':', 2)[1]));
            }
            else if (linha.StartsWith("MetaDeListaDeTarefas:", StringComparison.Ordinal))
            {
                _metas.Add(MetaDeListaDeTarefas.Criar(linha.Split(':', 2)[1]));
            }
        }

        Console.WriteLine("Metas carregadas com sucesso.");
    }

    private int LerInteiro(string pergunta, int minimo)
    {
        while (true)
        {
            Console.Write(pergunta);
            string entrada = Console.ReadLine() ?? "";
            if (int.TryParse(entrada, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valor)
                && valor >= minimo)
            {
                return valor;
            }
            Console.WriteLine($"Digite um número inteiro maior ou igual a {minimo}.");
        }
    }
}
