namespace ProjetoTransporte;

public class Veiculo
{
    public int Numero { get; }
    public int Capacidade { get; }

    public Veiculo(int numero, int capacidade)
    {
        if (numero <= 0 || capacidade <= 0)
            throw new ArgumentException("Numero e capacidade devem ser positivos.");
        Numero = numero;
        Capacidade = capacidade;
    }
}
