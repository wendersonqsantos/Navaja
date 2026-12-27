using Navaja.Domain;

namespace Navaja.Tests;

public class ServicoTests
{
    [Fact]
    public void Criar_ComNomeVazio_LancaArgumentException()
    {
        var acao = () => new Servico(nome: "  ", preco: 40m, duracaoMinutos: 30);

        Assert.Throws<ArgumentException>(acao);
    }

    [Fact]
    public void Criar_ComPrecoNegativo_LancaArgumentException()
    {
        var acao = () => new Servico(nome: "Corte", preco: -1m, duracaoMinutos: 30);

        Assert.Throws<ArgumentException>(acao);
    }

    [Fact]
    public void Criar_ComDuracaoZero_LancaArgumentException()
    {
        var acao = () => new Servico(nome: "Corte", preco: 40m, duracaoMinutos: 0);

        Assert.Throws<ArgumentException>(acao);
    }

    [Fact]
    public void Criar_ComDadosValidos_NasceAtivoEComNomeSemEspacos()
    {
        var servico = new Servico(nome: "  Corte social  ", preco: 40m, duracaoMinutos: 30);

        Assert.Equal("Corte social", servico.Nome);
        Assert.Equal(40m, servico.Preco);
        Assert.Equal(30, servico.DuracaoMinutos);
        Assert.True(servico.Ativo);
    }
}
