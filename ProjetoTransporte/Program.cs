namespace ProjetoTransporte;

public static class Program
{
    public static void Main()
    {
        Transporte sistema = new();
        while (true)
        {
            Console.WriteLine("\n====== SISTEMA DE TRANSPORTE ======");
            Console.WriteLine($"Jornada: {(sistema.JornadaAtiva ? "ATIVA" : "ENCERRADA")}");
            Console.WriteLine("0 - Finalizar");
            Console.WriteLine("1 - Cadastrar veiculo");
            Console.WriteLine("2 - Cadastrar garagem");
            Console.WriteLine("3 - Iniciar jornada");
            Console.WriteLine("4 - Encerrar jornada");
            Console.WriteLine("5 - Liberar viagem");
            Console.WriteLine("6 - Listar veiculos de uma garagem");
            Console.WriteLine("7 - Informar quantidade de viagens por rota");
            Console.WriteLine("8 - Listar viagens por rota");
            Console.WriteLine("9 - Informar passageiros transportados por rota");
            Console.Write("Opcao: ");
            string? entrada = Console.ReadLine();
            if (entrada == null) return;
            if (!int.TryParse(entrada, out int opcao))
            {
                Console.WriteLine("Opcao invalida.");
                continue;
            }

            try
            {
                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Programa finalizado.");
                        return;
                    case 1:
                    {
                        if (sistema.JornadaAtiva)
                            throw new InvalidOperationException("Encerre a jornada antes do cadastro.");
                        int numero = LerInteiro("Numero do veiculo: ");
                        int capacidade = LerInteiro("Capacidade de passageiros: ");
                        sistema.CadastrarVeiculo(numero, capacidade);
                        Console.WriteLine("Veiculo cadastrado.");
                        break;
                    }
                    case 2:
                    {
                        if (sistema.JornadaAtiva)
                            throw new InvalidOperationException("Encerre a jornada antes do cadastro.");
                        Console.Write("Nome da garagem: ");
                        sistema.CadastrarGaragem(Console.ReadLine() ?? "");
                        Console.WriteLine("Garagem cadastrada.");
                        break;
                    }
                    case 3:
                        sistema.IniciarJornada();
                        Console.WriteLine("Jornada iniciada. Veiculos distribuidos alternadamente.");
                        break;
                    case 4:
                    {
                        var relatorio = sistema.EncerrarJornada();
                        Console.WriteLine("\nRELATORIO DA JORNADA");
                        foreach (var item in relatorio)
                            Console.WriteLine($"Van {item.Numero}: {item.Passageiros} passageiros");
                        Console.WriteLine($"Total: {relatorio.Sum(r => r.Passageiros)} passageiros");
                        Console.WriteLine("Jornada encerrada. Historico de viagens limpo.");
                        break;
                    }
                    case 5:
                    {
                        if (!sistema.JornadaAtiva)
                            throw new InvalidOperationException("Inicie a jornada antes de liberar viagens.");
                        var (origem, destino) = LerRota(sistema);
                        Viagem viagem = sistema.LiberarViagem(origem, destino);
                        Console.WriteLine($"Van {viagem.Veiculo.Numero}: {viagem.Origem.Nome} -> {viagem.Destino.Nome}");
                        Console.WriteLine($"{viagem.Passageiros} passageiros transportados. Veiculo estacionado no destino.");
                        break;
                    }
                    case 6:
                    {
                        ExibirGaragens(sistema);
                        Garagem garagem = sistema.BuscarGaragem(LerInteiro("ID da garagem: "));
                        Console.WriteLine($"\nGaragem: {garagem.Nome}");
                        foreach (Veiculo veiculo in garagem.ListarVeiculos())
                            Console.WriteLine($"Van {veiculo.Numero} - {veiculo.Capacidade} lugares");
                        Console.WriteLine($"Quantidade de veiculos: {garagem.Quantidade}");
                        Console.WriteLine($"Potencial de transporte: {garagem.PotencialTransporte} passageiros");
                        if (garagem.ProximoVeiculo() is Veiculo proximo)
                            Console.WriteLine($"Proximo a sair: van {proximo.Numero}");
                        break;
                    }
                    case 7:
                    case 8:
                    case 9:
                    {
                        var (origem, destino) = LerRota(sistema);
                        List<Viagem> viagens = sistema.ConsultarViagens(origem, destino);
                        if (opcao == 7)
                            Console.WriteLine($"Quantidade de viagens: {viagens.Count}");
                        else if (opcao == 8)
                        {
                            if (viagens.Count == 0) Console.WriteLine("Nenhuma viagem registrada nessa rota.");
                            foreach (Viagem v in viagens)
                                Console.WriteLine($"{v.DataHora:dd/MM/yyyy HH:mm:ss} | Van {v.Veiculo.Numero} | {v.Origem.Nome} -> {v.Destino.Nome} | {v.Passageiros} passageiros");
                        }
                        else
                            Console.WriteLine($"Passageiros transportados: {viagens.Sum(v => v.Passageiros)}");
                        break;
                    }
                    default:
                        Console.WriteLine("Opcao invalida.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    private static int LerInteiro(string mensagem)
    {
        Console.Write(mensagem);
        if (!int.TryParse(Console.ReadLine(), out int valor) || valor <= 0)
            throw new ArgumentException("Informe um numero inteiro positivo.");
        return valor;
    }

    private static void ExibirGaragens(Transporte sistema)
    {
        foreach (Garagem garagem in sistema.Garagens)
            Console.WriteLine($"{garagem.Id} - {garagem.Nome}");
    }

    private static (int Origem, int Destino) LerRota(Transporte sistema)
    {
        ExibirGaragens(sistema);
        int origem = LerInteiro("ID da origem: ");
        int destino = LerInteiro("ID do destino: ");
        return (origem, destino);
    }
}
