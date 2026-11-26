# Projeto Transporte

Console Application em C# (.NET 8).

## Executar

Abra ProjetoTransporte.csproj no Visual Studio e pressione Ctrl+F5.
Alternativamente, na pasta do projeto, execute `dotnet run`.

## Premissas

- As oito vans iniciais possuem 15 lugares cada, pois o enunciado nao define capacidade. Novos veiculos possuem capacidade informada no cadastro.
- Cada viagem ocorre com lotacao completa e a chegada e simulada imediatamente.
- Os dados sao mantidos em memoria durante a execucao.
- A jornada encerrada limpa o historico de viagens e a jornada seguinte redistribui os veiculos.

## Teste manual sugerido

1. Tente liberar viagem antes de iniciar a jornada: deve ser bloqueado.
2. Inicie a jornada (3). Consulte as garagens 1 e 2 (6): quatro vans e 60 lugares cada.
3. Libere viagem da garagem 1 para a 2 (5): van 7, 15 passageiros.
4. Consulte a rota 1 -> 2 com as opcoes 7, 8 e 9: uma viagem, van 7, 15 passageiros.
5. Libere viagem da garagem 2 para a 1: a van 7 deve retornar primeiro.
6. Encerre a jornada (4): van 7 com 30 passageiros, demais com zero.
7. Consulte novamente a rota: zero viagens e passageiros.
8. Cadastre uma garagem e um veiculo; inicie nova jornada para verificar a distribuicao.
9. Durante uma jornada, tente cadastrar garagem ou veiculo: deve ser bloqueado.
10. Em uma jornada nova com as duas garagens originais, realize quatro viagens seguidas de 1 para 2; a quinta deve ser bloqueada. Uma viagem de retorno libera novamente a origem.

## Diagrama

Diagrama.mmd contem o diagrama de classes em Mermaid.
