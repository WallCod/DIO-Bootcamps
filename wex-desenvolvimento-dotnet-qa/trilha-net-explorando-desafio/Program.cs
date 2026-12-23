using System.Globalization;
using System.Text;
using DesafioProjetoHospedagem.Models;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo culturaPtBr = new CultureInfo("pt-BR");

// Cria os modelos de hóspedes e cadastra na lista de hóspedes
List<Pessoa> hospedes = new List<Pessoa>
{
    new Pessoa(nome: "Hóspede", sobrenome: "1"),
    new Pessoa(nome: "Hóspede", sobrenome: "2")
};

// Cria a suíte
Suite suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30);

// Cenário 1: Reserva padrão (5 dias, sem desconto)
Reserva reservaPadrao = new Reserva(diasReservados: 5);
reservaPadrao.CadastrarSuite(suite);
reservaPadrao.CadastrarHospedes(hospedes);

Console.WriteLine("=== Reserva Padrão (5 dias) ===");
Console.WriteLine($"Suíte: {suite.TipoSuite} (capacidade: {suite.Capacidade})");
Console.WriteLine($"Hóspedes: {reservaPadrao.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor total: {reservaPadrao.CalcularValorDiaria().ToString("C", culturaPtBr)}");

// Cenário 2: Reserva de 10 dias ou mais (desconto de 10%)
Reserva reservaComDesconto = new Reserva(diasReservados: 10);
reservaComDesconto.CadastrarSuite(suite);
reservaComDesconto.CadastrarHospedes(hospedes);

Console.WriteLine("\n=== Reserva com Desconto (10 dias - 10% OFF) ===");
Console.WriteLine($"Hóspedes: {reservaComDesconto.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor total: {reservaComDesconto.CalcularValorDiaria().ToString("C", culturaPtBr)}");

// Cenário 3: Validação de capacidade excedida
Console.WriteLine("\n=== Validação de Capacidade ===");
try
{
    List<Pessoa> grupoExcedente = new List<Pessoa>(hospedes)
    {
        new Pessoa(nome: "Hóspede", sobrenome: "3")
    };

    Reserva reservaExcedente = new Reserva(diasReservados: 3);
    reservaExcedente.CadastrarSuite(suite);
    reservaExcedente.CadastrarHospedes(grupoExcedente);
}
catch (Exception ex)
{
    Console.WriteLine($"Exceção esperada capturada: {ex.Message}");
}
