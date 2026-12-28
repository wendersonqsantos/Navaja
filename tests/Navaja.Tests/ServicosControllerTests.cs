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

    private static ServicoRequest Pedido(
        Guid barbeariaId,
        string nome = "Corte",
        decimal preco = 40m,
        int duracao = 30) =>
        new()
        {
            Nome = nome,
            Preco = preco,
            DuracaoMinutos = duracao,
            BarbeariaId = barbeariaId
        };

    private static async Task<Barbearia> CriarBarbearia(
        NavajaDbContext db)
    {
        var barbearia = new Barbearia("Barbearia Teste");
        db.Barbearias.Add(barbearia);
        await db.SaveChangesAsync();
        return barbearia;
    }

    [Fact]
    public async Task CriarEBuscar_ServicoValido_PersisteERetornaOsDados()
    {
        await using var db = CriarDb();
        var barbearia = await CriarBarbearia(db);
        var controller = new ServicosController(db);

        var criado = await controller.Criar(Pedido(barbearia.Id));
        var resultado = Assert.IsType<CreatedAtActionResult>(criado.Result);
        var resposta = Assert.IsType<ServicoResponse>(resultado.Value);

        var buscado = await controller.Obter(resposta.Id);
        var resultadoBusca = Assert.IsType<OkObjectResult>(buscado.Result);
        var dados = Assert.IsType<ServicoResponse>(resultadoBusca.Value);

        Assert.Equal("Corte", dados.Nome);
        Assert.Equal(40m, dados.Preco);
        Assert.Equal(30, dados.DuracaoMinutos);
        Assert.True(dados.Ativo);
    }

    [Fact]
    public async Task Listar_RetornaSomenteAtivosDaBarbeariaOrdenadosPorNome()
    {
        await using var db = CriarDb();

        var barbearia = await CriarBarbearia(db);
        var outraBarbearia = await CriarBarbearia(db);

        var desativado = new Servico("Barba", 30m, 20, barbearia.Id);
        desativado.Desativar();

        db.Servicos.AddRange(
            new Servico("Pigmentação", 60m, 45, barbearia.Id),
            new Servico("Corte", 40m, 30, barbearia.Id),
            desativado,
            new Servico("Serviço de outra barbearia", 50m, 30, outraBarbearia.Id));

        await db.SaveChangesAsync();

        var controller = new ServicosController(db);
        var lista = await controller.Listar(barbearia.Id);

        var resultado = Assert.IsType<OkObjectResult>(lista.Result);
        var servicos = Assert.IsType<List<ServicoResponse>>(resultado.Value);

        Assert.Equal(
            new[] { "Corte", "Pigmentação" },
            servicos.Select(s => s.Nome));
    }
    [Fact]
    public async Task Atualizar_ServicoExistente_AlteraNomePrecoEDuracao()
    {
        await using var db = CriarDb();
        var barbearia = await CriarBarbearia(db);
        var controller = new ServicosController(db);

        var criado = await controller.Criar(Pedido(barbearia.Id));
        var id = Assert.IsType<ServicoResponse>(
            Assert.IsType<CreatedAtActionResult>(criado.Result).Value).Id;

        var resultado = await controller.Atualizar(
            id, Pedido(barbearia.Id, "Corte + barba", 70m, 60));

        var buscado = await controller.Obter(id);
        var resultadoBusca = Assert.IsType<OkObjectResult>(buscado.Result);
        var dados = Assert.IsType<ServicoResponse>(resultadoBusca.Value);

        Assert.IsType<NoContentResult>(resultado);
        Assert.Equal("Corte + barba", dados.Nome);
        Assert.Equal(70m, dados.Preco);
        Assert.Equal(60, dados.DuracaoMinutos);
    }

    [Fact]
    public async Task Desativar_ServicoExistente_SaiDaListagemMasContinuaNoBanco()
    {
        await using var db = CriarDb();
        var barbearia = await CriarBarbearia(db);
        var controller = new ServicosController(db);

        var criado = await controller.Criar(Pedido(barbearia.Id));
        var id = Assert.IsType<ServicoResponse>(
            Assert.IsType<CreatedAtActionResult>(criado.Result).Value).Id;

        var resultado = await controller.Desativar(id);
        var lista = await controller.Listar(barbearia.Id);

        var resultadoLista = Assert.IsType<OkObjectResult>(lista.Result);
        var servicos = Assert.IsType<List<ServicoResponse>>(resultadoLista.Value);

        Assert.IsType<NoContentResult>(resultado);
        Assert.Empty(servicos);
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
        var barbearia = await CriarBarbearia(db);
        var controller = new ServicosController(db);

        var resultado = await controller.Atualizar(
            Guid.NewGuid(), Pedido(barbearia.Id));

        Assert.IsType<NotFoundResult>(resultado);
    }
}
