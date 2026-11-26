namespace ProjetoTransporte;

public class Garagem
{
    private readonly Stack<Veiculo> veiculos = new();
    public int Id { get; }
    public string Nome { get; }
    public int Quantidade => veiculos.Count;
    public int PotencialTransporte => veiculos.Sum(v => v.Capacidade);

    public Garagem(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public void Estacionar(Veiculo veiculo) => veiculos.Push(veiculo);

    public Veiculo RetirarVeiculo()
    {
        if (veiculos.Count == 0)
            throw new InvalidOperationException("Garagem vazia. Aguarde o retorno de um veiculo.");
        return veiculos.Pop();
    }

    public Veiculo? ProximoVeiculo() => veiculos.Count > 0 ? veiculos.Peek() : null;
    public Veiculo[] ListarVeiculos() => veiculos.ToArray();
    public void Limpar() => veiculos.Clear();
}
