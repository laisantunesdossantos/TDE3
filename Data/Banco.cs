using SistemaVendas.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace SistemaVendas.Data;

// Conexão única, criada sob demanda (Lazy garante uma só inicialização)
public class Banco
{
    private readonly Lazy<Task<SQLiteAsyncConnection>> _conexao = new(async () =>
    {
        // Arquivo do banco fica na pasta de dados do app
        var caminho = Path.Combine(FileSystem.AppDataDirectory, "sistemavendas.db3");
        var db = new SQLiteAsyncConnection(caminho);

        // Cria as 4 tabelas se ainda não existirem
        await db.CreateTablesAsync<Cliente, Produto, Compra, ItemCompra>();
        return db;
    });

    public Task<SQLiteAsyncConnection> Conexao() => _conexao.Value;
}
