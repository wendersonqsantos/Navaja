using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Navaja.Api.Controllers;
using Navaja.Api.Dtos;
using Navaja.Domain;
using Navaja.Infrastructure;

namespace Navaja.Tests;

public class ServicosControllerTests
{
    private static NavajaDbContext CriarDb() =>
        new(new DbContextOptionsBuilder<NavajaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static ServicoRequest Pedido(string nome = "Corte", decimal preco = 40m, int duracao = 30) =>
        new() { Nome = nome, Preco = preco, DuracaoMinutos = duracao };

    [Fact]
    public async Task CriarEBuscar_ServicoValido_PersisteERetornaOsDados()
    {
        await using var db = CriarDb();
        var controller = new ServicosController(db);

        var criado = await controller.Criar(Pedido());
        var resultado = Assert.IsType<CreatedAtActionResult>(criado.Result);
        var resposta = Assert.IsType<ServicoResponse>(resultado.Value);

        var buscado = await controller.Obter(resposta.Id);

        Assert.NotNull(buscado.Value);
        Assert.Equal("Corte", buscado.Value!.Nome);
        Assert.Equal(40m, buscado.Value.Preco);
        Assert.Equal(30, buscado.Value.DuracaoMinutos);
        Assert.True(buscado.Value.Ativo);
    }

    [Fact]
    public async Task Listar_RetornaSomenteAtivosOrdenadosPorNome()
    {
        await using var db = CriarDb();
        var desativado = new Servico("Barba", 30m, 20);
        desativado.Desativar();
        db.Servicos.AddRange(
            new Servico("Pigmentação", 60m, 45),
            new Servico("Corte", 40m, 30),
            desativado);
        await db.SaveChangesAsync();
        var controller = new ServicosController(db);

        var lista = await controller.Listar();

        Assert.NotNull(lista.Value);
        Assert.Equal(new[] { "Corte", "Pigmentação" }, lista.Value!.Select(s => s.Nome));
    }

    [Fact]
    public async Task Atualizar_ServicoExistente_AlteraNomePrecoEDuracao()
    {
        await using var db = CriarDb();
        var controller = new ServicosController(db);
        var criado = await controller.Criar(Pedido());
        var id = Assert.IsType<ServicoResponse>(
            Assert.IsType<CreatedAtActionResult>(criado.Result).Value).Id;

        var resultado = await controller.Atualizar(id, Pedido("Corte + barba", 70m, 60));
        var buscado = await controller.Obter(id);

        Assert.IsType<NoContentResult>(resultado);
        Assert.Equal("Corte + barba", buscado.Value!.Nome);
        Assert.Equal(70m, buscado.Value.Preco);
        Assert.Equal(60, buscado.Value.DuracaoMinutos);
    }

    [Fact]
    public async Task Desativar_ServicoExistente_SaiDaListagemMasContinuaNoBanco()
    {
        await using var db = CriarDb();
        var controller = new ServicosController(db);
        var criado = await controller.Criar(Pedido());
        var id = Assert.IsType<ServicoResponse>(
            Assert.IsType<CreatedAtActionResult>(criado.Result).Value).Id;

        var resultado = await controller.Desativar(id);
        var lista = await controller.Listar();

        Assert.IsType<NoContentResult>(resultado);
        Assert.Empty(lista.Value!);
        Assert.False((await db.Servicos.SingleAsync()).Ativo);
    }

    [Fact]
    public async Task Obter_IdInexistente_RetornaNotFound()
    {
        await using var db = CriarDb();
        var controller = new ServicosController(db);

        var resultado = await controller.Obter(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(resultado.Result);
    }

    [Fact]
    public async Task Atualizar_IdInexistente_RetornaNotFound()
    {
        await using var db = CriarDb();
        var controller = new ServicosController(db);

        var resultado = await controller.Atualizar(Guid.NewGuid(), Pedido());

        Assert.IsType<NotFoundResult>(resultado);
    }
}
