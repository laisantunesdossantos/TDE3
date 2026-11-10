using SistemaVendas.Data;
using SistemaVendas.Models;
using SQLite;
using SQLiteNetExtensionsAsync.Extensions;

namespace SistemaVendas.Services;

// Regras de Compra e ItemCompra juntas: todo item mexe no estoque do produto
// e no valor total da compra, por isso cada operação roda em uma transação.
public class CompraService
{
    private readonly Banco _banco;
    public CompraService(Banco banco) => _banco = banco;

    // ---------- Compra ----------

    public async Task<List<Compra>> Listar()
    {
        var db = await _banco.Conexao();
        var compras = await db.GetAllWithChildrenAsync<Compra>();
        return compras.OrderByDescending(c => c.DataCompra).ThenByDescending(c => c.CodigoCompra).ToList();
    }

    public async Task<Compra?> Obter(int codigo)
    {
        var db = await _banco.Conexao();
        if (await db.FindAsync<Compra>(codigo) == null) return null;
        return await db.GetWithChildrenAsync<Compra>(codigo, recursive: true);
    }

    // CREATE: grava a compra e os itens juntos.
    // Transação = ou grava tudo, ou nada (se faltar estoque, desfaz tudo).
    public async Task Incluir(Compra compra, List<ItemCompra> itens)
    {
        if (itens.Count == 0) throw new RegraException("A compra precisa de pelo menos um item.");
        if (itens.GroupBy(i => i.CodigoProduto).Any(g => g.Count() > 1))
            throw new RegraException("O mesmo produto foi adicionado mais de uma vez.");

        var db = await _banco.Conexao();
        await ValidarCabecalho(db, compra);

        try
        {
            await db.RunInTransactionAsync(con =>
            {
                compra.ValorTotal = 0;
                con.Insert(compra);

                foreach (var item in itens)
                {
                    item.CodigoItem = 0;
                    item.CodigoCompra = compra.CodigoCompra;
                    BaixarEstoque(con, item);
                    con.Insert(item);
                }

                RecalcularTotal(con, compra.CodigoCompra);
            });
        }
        catch
        {
            // Transação desfeita: devolve o objeto ao estado de "compra nova"
            compra.CodigoCompra = 0;
            itens.ForEach(i => { i.CodigoItem = 0; i.CodigoCompra = 0; });
            throw;
        }
    }

    // UPDATE: altera só cliente e data (o total vem dos itens)
    public async Task AlterarCabecalho(Compra compra)
    {
        var db = await _banco.Conexao();
        await ValidarCabecalho(db, compra);

        var atual = await db.FindAsync<Compra>(compra.CodigoCompra)
                    ?? throw new RegraException("Compra não existe mais.");
        atual.CodigoCliente = compra.CodigoCliente;
        atual.DataCompra = compra.DataCompra.Date;
        await db.UpdateAsync(atual);
    }

    // DELETE: apaga os itens primeiro (devolvendo o estoque) e depois a compra
    public async Task Excluir(int codigoCompra)
    {
        var db = await _banco.Conexao();
        await db.RunInTransactionAsync(con =>
        {
            var itens = con.Table<ItemCompra>().Where(i => i.CodigoCompra == codigoCompra).ToList();
            foreach (var item in itens)
            {
                DevolverEstoque(con, item.CodigoProduto, item.Quantidade);
                con.Delete(item);
            }
            con.Delete<Compra>(codigoCompra);
        });
    }

    // ---------- ItemCompra ----------

    // Adiciona item em compra já existente: baixa estoque e recalcula total
    public async Task IncluirItem(ItemCompra item)
    {
        var db = await _banco.Conexao();
        await db.RunInTransactionAsync(con =>
        {
            if (con.Find<Compra>(item.CodigoCompra) == null)
                throw new RegraException("Compra não encontrada.");
            if (con.Table<ItemCompra>().Count(i => i.CodigoCompra == item.CodigoCompra && i.CodigoProduto == item.CodigoProduto) > 0)
                throw new RegraException("Produto já está nesta compra; altere a quantidade do item.");

            item.CodigoItem = 0;
            BaixarEstoque(con, item);
            con.Insert(item);
            RecalcularTotal(con, item.CodigoCompra);
        });
    }

    public async Task AlterarItem(ItemCompra item)
    {
        var db = await _banco.Conexao();
        await db.RunInTransactionAsync(con =>
        {
            var antigo = con.Find<ItemCompra>(item.CodigoItem)
                         ?? throw new RegraException("Item não existe mais.");
            if (con.Table<ItemCompra>().Count(i => i.CodigoCompra == antigo.CodigoCompra
                    && i.CodigoProduto == item.CodigoProduto && i.CodigoItem != item.CodigoItem) > 0)
                throw new RegraException("Este produto já está em outro item da compra.");

            // Desfaz o efeito do item antigo antes de aplicar o novo
            DevolverEstoque(con, antigo.CodigoProduto, antigo.Quantidade);

            item.CodigoCompra = antigo.CodigoCompra;
            BaixarEstoque(con, item);
            con.Update(item);
            RecalcularTotal(con, item.CodigoCompra);
        });
    }

    // Remove item: devolve o estoque e recalcula o total
    public async Task ExcluirItem(int codigoItem)
    {
        var db = await _banco.Conexao();
        await db.RunInTransactionAsync(con =>
        {
            var item = con.Find<ItemCompra>(codigoItem)
                       ?? throw new RegraException("Item não existe mais.");
            if (con.Table<ItemCompra>().Count(i => i.CodigoCompra == item.CodigoCompra) == 1)
                throw new RegraException("A compra precisa ter pelo menos um item. Para remover tudo, exclua a compra.");

            DevolverEstoque(con, item.CodigoProduto, item.Quantidade);
            con.Delete(item);
            RecalcularTotal(con, item.CodigoCompra);
        });
    }

    // ---------- Auxiliares ----------

    private static async Task ValidarCabecalho(SQLiteAsyncConnection db, Compra c)
    {
        if (c.CodigoCliente <= 0 || await db.FindAsync<Cliente>(c.CodigoCliente) == null)
            throw new RegraException("Selecione um cliente válido.");
        if (c.DataCompra.Date > DateTime.Today)
            throw new RegraException("A data da compra não pode ser futura.");
        if (c.DataCompra.Year < 2000)
            throw new RegraException("Data da compra inválida.");
        c.DataCompra = c.DataCompra.Date;
    }

    // Valida quantidade/estoque, calcula o parcial e retira do estoque
    private static void BaixarEstoque(SQLiteConnection con, ItemCompra item)
    {
        if (item.Quantidade <= 0) throw new RegraException("Quantidade deve ser maior que zero.");

        var produto = con.Find<Produto>(item.CodigoProduto)
                      ?? throw new RegraException("Selecione um produto válido.");
        if (produto.QtdEstoque < item.Quantidade)
            throw new RegraException($"Estoque insuficiente de {produto.NomeProduto} (disponível: {produto.QtdEstoque}).");

        produto.QtdEstoque -= item.Quantidade;
        con.Update(produto);
        item.ValorParcial = produto.Preco * item.Quantidade;
    }

    private static void DevolverEstoque(SQLiteConnection con, int codigoProduto, int quantidade)
    {
        var produto = con.Find<Produto>(codigoProduto);
        if (produto == null) return;
        produto.QtdEstoque += quantidade;
        con.Update(produto);
    }

    // ValorTotal da compra = soma dos ValorParcial dos itens
    private static void RecalcularTotal(SQLiteConnection con, int codigoCompra)
    {
        var compra = con.Find<Compra>(codigoCompra);
        if (compra == null) return;
        compra.ValorTotal = con.Table<ItemCompra>()
            .Where(i => i.CodigoCompra == codigoCompra)
            .ToList()
            .Sum(i => i.ValorParcial);
        con.Update(compra);
    }
}
