using System.Reflection;
using DesafioPOO.Models;
using Xunit;

namespace DesafioPOO.Tests;

[CollectionDefinition("ConsoleOutput", DisableParallelization = true)]
public class ConsoleOutputCollection { }

[Collection("ConsoleOutput")]
public class SmartphoneTests
{
    private static string CaptureConsoleOutput(Action action)
    {
        var originalOut = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);
            action();
            return writer.ToString().Trim();
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Smartphone_DeveSerClasseAbstrataComContratoDoDiagrama()
    {
        var type = typeof(Smartphone);

        Assert.True(type.IsAbstract);
        Assert.NotNull(type.GetProperty("Numero", BindingFlags.Public | BindingFlags.Instance));
        Assert.NotNull(type.GetProperty("Modelo", BindingFlags.NonPublic | BindingFlags.Instance));
        Assert.NotNull(type.GetProperty("IMEI", BindingFlags.NonPublic | BindingFlags.Instance));
        Assert.NotNull(type.GetProperty("Memoria", BindingFlags.NonPublic | BindingFlags.Instance));

        var metodoInstalar = type.GetMethod("InstalarAplicativo", BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(metodoInstalar);
        Assert.True(metodoInstalar!.IsAbstract);
    }

    [Fact]
    public void Nokia_DeveHerdarDeSmartphoneEInstalarAplicativoComComportamentoProprio()
    {
        Smartphone nokia = new Nokia("11999990001", "Nokia G60 5G", "111111111111111", 128);

        Assert.Equal("11999990001", nokia.Numero);

        var saida = CaptureConsoleOutput(() => nokia.InstalarAplicativo("WhatsApp"));
        Assert.Contains("WhatsApp", saida);
        Assert.Contains("Nokia", saida);
    }

    [Fact]
    public void Iphone_DeveHerdarDeSmartphoneEInstalarAplicativoComComportamentoProprio()
    {
        Smartphone iphone = new Iphone("11988880002", "iPhone 15 Pro", "222222222222222", 256);

        Assert.Equal("11988880002", iphone.Numero);

        var saida = CaptureConsoleOutput(() => iphone.InstalarAplicativo("Telegram"));
        Assert.Contains("Telegram", saida);
        Assert.Contains("iPhone", saida);
    }

    [Fact]
    public void Smartphone_DeveLigarEReceberLigacao()
    {
        Smartphone celular = new Nokia("11999990001", "Nokia 3310", "333333333333333", 16);

        var ligar = CaptureConsoleOutput(celular.Ligar);
        var receber = CaptureConsoleOutput(celular.ReceberLigacao);

        Assert.Equal("Ligando...", ligar);
        Assert.Equal("Recebendo ligação...", receber);
    }

    [Theory]
    [InlineData("", "Nokia", "111", 64)]
    [InlineData("11999990001", "", "111", 64)]
    [InlineData("11999990001", "Nokia", "", 64)]
    public void Construtor_DeveRejeitarDadosTextuaisVazios(string numero, string modelo, string imei, int memoria)
    {
        Assert.Throws<ArgumentException>(() => new Nokia(numero, modelo, imei, memoria));
        Assert.Throws<ArgumentException>(() => new Iphone(numero, modelo, imei, memoria));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-64)]
    public void Construtor_DeveRejeitarMemoriaNaoPositiva(int memoriaInvalida)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Nokia("11999990001", "Nokia", "111", memoriaInvalida));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Iphone("11988880002", "iPhone", "222", memoriaInvalida));
    }

    [Fact]
    public void InstalarAplicativo_DeveRejeitarNomeVazio()
    {
        Smartphone nokia = new Nokia("11999990001", "Nokia", "111", 64);
        Smartphone iphone = new Iphone("11988880002", "iPhone", "222", 128);

        Assert.Throws<ArgumentException>(() => nokia.InstalarAplicativo("   "));
        Assert.Throws<ArgumentException>(() => iphone.InstalarAplicativo(""));
    }
}
