using DesafioProjetoHospedagem.Models;
using Xunit;

namespace DesafioProjetoHospedagem.Tests;

public class ReservaTests
{
    private static Suite CriarSuitePadrao(int capacidade = 2, decimal valorDiaria = 30m)
        => new(tipoSuite: "Premium", capacidade: capacidade, valorDiaria: valorDiaria);

    private static List<Pessoa> CriarHospedes(int quantidade)
        => Enumerable.Range(1, quantidade)
            .Select(i => new Pessoa(nome: "Hóspede", sobrenome: i.ToString()))
            .ToList();

    [Theory]
    [InlineData(0, 30, 0)]
    [InlineData(5, 30, 150)]
    [InlineData(9, 30, 270)]
    public void CalcularValorDiaria_AbaixoDeDezDias_NaoAplicaDesconto(int dias, decimal valorDiaria, decimal esperado)
    {
        var reserva = new Reserva(dias);
        reserva.CadastrarSuite(CriarSuitePadrao(valorDiaria: valorDiaria));
        reserva.CadastrarHospedes(CriarHospedes(2));

        decimal total = reserva.CalcularValorDiaria();

        Assert.Equal(esperado, total);
    }

    [Theory]
    [InlineData(10, 30, 270)]
    [InlineData(15, 100, 1350)]
    public void CalcularValorDiaria_DezDiasOuMais_AplicaDescontoDeDezPorcento(int dias, decimal valorDiaria, decimal esperado)
    {
        var reserva = new Reserva(dias);
        reserva.CadastrarSuite(CriarSuitePadrao(valorDiaria: valorDiaria));
        reserva.CadastrarHospedes(CriarHospedes(2));

        decimal total = reserva.CalcularValorDiaria();

        Assert.Equal(esperado, total);
    }

    [Fact]
    public void CadastrarHospedes_DentroDaCapacidade_RetornaQuantidadeCorreta()
    {
        var reserva = new Reserva(3);
        reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 2));
        reserva.CadastrarHospedes(CriarHospedes(2));

        Assert.Equal(2, reserva.ObterQuantidadeHospedes());
        Assert.Equal(2, reserva.Hospedes.Count);
    }

    [Fact]
    public void CadastrarHospedes_AcimaDaCapacidade_LancaInvalidOperationException()
    {
        var reserva = new Reserva(3);
        reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 2));

        var ex = Assert.Throws<InvalidOperationException>(() => reserva.CadastrarHospedes(CriarHospedes(3)));

        Assert.Contains("capacidade da suíte", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CadastrarHospedes_MutacaoExternaDaListaAposCadastro_NaoViolaCapacidade()
    {
        var reserva = new Reserva(4);
        reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 2));
        var listaExterna = CriarHospedes(2);

        reserva.CadastrarHospedes(listaExterna);
        listaExterna.Add(new Pessoa("Invasor", "Externo"));

        Assert.Equal(2, reserva.ObterQuantidadeHospedes());
        Assert.Equal(2, reserva.Hospedes.Count);
    }

    [Fact]
    public void CadastrarHospedes_ListaComItemNulo_LancaArgumentException()
    {
        var reserva = new Reserva(2);
        reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 2));
        var listaComNulo = new List<Pessoa> { new("Hóspede", "1"), null };

        Assert.Throws<ArgumentException>(() => reserva.CadastrarHospedes(listaComNulo));
    }

    [Fact]
    public void CadastrarHospedes_SemSuiteCadastrada_LancaInvalidOperationException()
    {
        var reserva = new Reserva(2);

        Assert.Throws<InvalidOperationException>(() => reserva.CadastrarHospedes(CriarHospedes(1)));
    }

    [Fact]
    public void CadastrarHospedes_ListaNula_LancaArgumentNullException()
    {
        var reserva = new Reserva(2);
        reserva.CadastrarSuite(CriarSuitePadrao());

        Assert.Throws<ArgumentNullException>(() => reserva.CadastrarHospedes(null));
    }

    [Fact]
    public void CadastrarSuite_Nula_LancaArgumentNullException()
    {
        var reserva = new Reserva(2);

        Assert.Throws<ArgumentNullException>(() => reserva.CadastrarSuite(null));
    }

    [Fact]
    public void CadastrarSuite_MenorQueHospedesJaCadastrados_LancaInvalidOperationException()
    {
        var reserva = new Reserva(3);
        reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 3));
        reserva.CadastrarHospedes(CriarHospedes(3));

        Assert.Throws<InvalidOperationException>(() => reserva.CadastrarSuite(CriarSuitePadrao(capacidade: 2)));
    }

    [Fact]
    public void DiasReservados_Negativo_LancaArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Reserva(-1));
    }

    [Fact]
    public void CalcularValorDiaria_SemSuiteCadastrada_LancaInvalidOperationException()
    {
        var reserva = new Reserva(5);

        Assert.Throws<InvalidOperationException>(() => reserva.CalcularValorDiaria());
    }
}
