using SistemaVendas.Data;
using SistemaVendas.Models;

namespace SistemaVendas.Services;

// Back-end do produto: validações + CRUD (mesma ideia do ClienteService)
public class ProdutoService
{
    private readonly Banco _banco;
    public ProdutoService(Banco banco) => _banco = banco;

    public async Task<List<Produto>> Buscar(string? termo)
    {
        var db = await _banco.Conexao();
        var lista = await db.Table<Produto>().OrderBy(p => p.NomeProduto).ToListAsync();
        if (string.IsNullOrWhiteSpace(termo)) return lista;

        termo = termo.Trim();
        return lista.Where(p => p.NomeProduto.Contains(termo, StringComparison.OrdinalIgnoreCase)
                             || p.Tipo.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public async Task<Produto?> Obter(int codigo)
    {
        var db = await _banco.Conexao();
        return await db.FindAsync<Produto>(codigo);
    }

    // CREATE / UPDATE com validações antes de gravar
    public async Task Salvar(Produto p)
    {
        p.NomeProduto = (p.NomeProduto ?? "").Trim();
        p.Tipo = (p.Tipo ?? "").Trim();

        if (p.NomeProduto.Length < 2 || p.NomeProduto.Length > 50)
            throw new RegraException("Nome do produto deve ter entre 2 e 50 caracteres.");
        if (p.Tipo.Length < 2 || p.Tipo.Length > 50)
            throw new RegraException("Tipo deve ter entre 2 e 50 caracteres.");
        if (p.Preco <= 0) throw new RegraException("Preço deve ser maior que zero.");
        if (decimal.Round(p.Preco, 2) != p.Preco) throw new RegraException("Preço aceita no máximo 2 casas decimais.");
        if (p.QtdEstoque < 0) throw new RegraException("Estoque não pode ser negativo.");

        var db = await _banco.Conexao();
        bool duplicado = await db.Table<Produto>()
            .Where(x => x.NomeProduto == p.NomeProduto && x.Tipo == p.Tipo && x.CodigoProduto != p.CodigoProduto)
            .CountAsync() > 0;
        if (duplicado) throw new RegraException("Já existe um produto com este nome e tipo.");

        if (p.CodigoProduto == 0) await db.InsertAsync(p);
        else if (await db.UpdateAsync(p) == 0) throw new RegraException("Produto não existe mais.");
    }

    // DELETE: produto que já foi vendido não pode ser excluído
    public async Task Excluir(int codigo)
    {
        var db = await _banco.Conexao();
        if (await db.Table<ItemCompra>().Where(i => i.CodigoProduto == codigo).CountAsync() > 0)
            throw new RegraException("Produto aparece em compras e não pode ser excluído.");
        await db.DeleteAsync<Produto>(codigo);
    }
}
