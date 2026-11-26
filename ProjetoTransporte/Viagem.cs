namespace ProjetoTransporte;

public class Viagem
{
    public Veiculo Veiculo { get; }
    public Garagem Origem { get; }
    public Garagem Destino { get; }
    public int Passageiros { get; }
    public DateTime DataHora { get; }

    public Viagem(Veiculo veiculo, Garagem origem, Garagem destino)
    {
        Veiculo = veiculo;
        Origem = origem;
        Destino = destino;
        Passageiros = veiculo.Capacidade;
        DataHora = DateTime.Now;
    }
}
