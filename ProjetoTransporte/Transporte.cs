namespace ProjetoTransporte;

public class Transporte
{
    private readonly List<Veiculo> veiculos = new();
    private readonly List<Garagem> garagens = new();
    private readonly List<Viagem> viagens = new();
    public bool JornadaAtiva { get; private set; }
    public IReadOnlyList<Garagem> Garagens => garagens.AsReadOnly();

    public Transporte()
    {
        CadastrarGaragem("Congonhas");
        CadastrarGaragem("Guarulhos");
        // Capacidade inicial adotada como premissa, pois o enunciado nao informa.
        for (int i = 1; i <= 8; i++)
            CadastrarVeiculo(i, 15);
    }

    private void ExigirJornadaEncerrada()
    {
        if (JornadaAtiva)
            throw new InvalidOperationException("Encerre a jornada antes de realizar esta operacao.");
    }

    public void CadastrarVeiculo(int numero, int capacidade)
    {
        ExigirJornadaEncerrada();
        if (veiculos.Any(v => v.Numero == numero))
            throw new ArgumentException("Ja existe um veiculo com esse numero.");
        veiculos.Add(new Veiculo(numero, capacidade));
    }

    public void CadastrarGaragem(string nome)
    {
        ExigirJornadaEncerrada();
        nome = nome.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe um nome valido.");
        if (garagens.Any(g => string.Equals(g.Nome, nome, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Garagem ja cadastrada.");
        garagens.Add(new Garagem(garagens.Count + 1, nome));
    }

    public Garagem BuscarGaragem(int id) => garagens.FirstOrDefault(g => g.Id == id)
        ?? throw new ArgumentException("Garagem nao encontrada.");

    public void IniciarJornada()
    {
        ExigirJornadaEncerrada();
        if (garagens.Count < 2 || veiculos.Count == 0)
            throw new InvalidOperationException("Sao necessarias duas garagens e pelo menos um veiculo.");
        foreach (Garagem garagem in garagens)
            garagem.Limpar();
        for (int i = 0; i < veiculos.Count; i++)
            garagens[i % garagens.Count].Estacionar(veiculos[i]);
        JornadaAtiva = true;
    }

    public List<(int Numero, int Passageiros)> EncerrarJornada()
    {
        if (!JornadaAtiva)
            throw new InvalidOperationException("Nenhuma jornada esta ativa.");
        var relatorio = veiculos.OrderBy(v => v.Numero)
            .Select(v => (Numero: v.Numero, Passageiros: viagens
                .Where(t => t.Veiculo.Numero == v.Numero).Sum(t => t.Passageiros)))
            .ToList();
        viagens.Clear();
        JornadaAtiva = false;
        return relatorio;
    }

    public Viagem LiberarViagem(int origemId, int destinoId)
    {
        if (!JornadaAtiva)
            throw new InvalidOperationException("Inicie a jornada antes de liberar viagens.");
        var (origem, destino) = ValidarRota(origemId, destinoId);
        Veiculo veiculo = origem.RetirarVeiculo();
        Viagem viagem = new(veiculo, origem, destino);
        // A simulacao considera a chegada imediata ao destino.
        destino.Estacionar(veiculo);
        viagens.Add(viagem);
        return viagem;
    }

    private (Garagem Origem, Garagem Destino) ValidarRota(int origemId, int destinoId)
    {
        Garagem origem = BuscarGaragem(origemId);
        Garagem destino = BuscarGaragem(destinoId);
        if (origem.Id == destino.Id)
            throw new ArgumentException("Origem e destino devem ser diferentes.");
        return (origem, destino);
    }

    public List<Viagem> ConsultarViagens(int origemId, int destinoId)
    {
        ValidarRota(origemId, destinoId);
        return viagens.Where(v => v.Origem.Id == origemId && v.Destino.Id == destinoId).ToList();
    }
}
