using System.Text.RegularExpressions;
using SistemaVendas.Data;
using SistemaVendas.Models;

namespace SistemaVendas.Services;

// Service = back-end do cliente: valida os dados e faz o CRUD no banco.
// As telas nunca acessam o banco diretamente, sempre passam por aqui.
public class ClienteService
{
    private readonly Banco _banco;
    public ClienteService(Banco banco) => _banco = banco;

    // READ: lista todos, ou filtra por nome/RG
    public async Task<List<Cliente>> Buscar(string? termo)
    {
        var db = await _banco.Conexao();
        var lista = await db.Table<Cliente>().OrderBy(c => c.Nome).ToListAsync();
        if (string.IsNullOrWhiteSpace(termo)) return lista;

        termo = termo.Trim();
        return lista.Where(c => c.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)
                             || c.RG.ToString().Contains(termo)).ToList();
    }

    public async Task<Cliente?> Obter(int codigo)
    {
        var db = await _banco.Conexao();
        return await db.FindAsync<Cliente>(codigo);
    }

    // CREATE / UPDATE: código 0 = cliente novo (insert), senão altera (update)
    public async Task Salvar(Cliente c)
    {
        Validar(c);
        var db = await _banco.Conexao();

        // Validação que depende do banco: RG não pode se repetir
        bool rgRepetido = await db.Table<Cliente>()
            .Where(x => x.RG == c.RG && x.CodigoCliente != c.CodigoCliente)
            .CountAsync() > 0;
        if (rgRepetido) throw new RegraException("RG já cadastrado para outro cliente.");

        if (c.CodigoCliente == 0) await db.InsertAsync(c);
        else if (await db.UpdateAsync(c) == 0) throw new RegraException("Cliente não existe mais.");
    }

    // DELETE: bloqueado se o cliente tiver compras (integridade referencial)
    public async Task Excluir(int codigo)
    {
        var db = await _banco.Conexao();
        if (await db.Table<Compra>().Where(x => x.CodigoCliente == codigo).CountAsync() > 0)
            throw new RegraException("Cliente possui compras registradas; exclua as compras antes.");
        await db.DeleteAsync<Cliente>(codigo);
    }

    // Validações de back-end: se algo estiver errado, lança RegraException
    // e a tela mostra a mensagem para o usuário
    private static void Validar(Cliente c)
    {
        c.Nome = (c.Nome ?? "").Trim();
        c.Telefone = (c.Telefone ?? "").Trim();

        if (c.Nome.Length < 3) throw new RegraException("Nome deve ter ao menos 3 caracteres.");
        if (c.Nome.Length > 50) throw new RegraException("Nome deve ter no máximo 50 caracteres.");
        if (c.RG <= 0 || c.RG > 9_999_999_999) throw new RegraException("RG deve ter de 1 a 10 dígitos numéricos.");

        int digitos = c.Telefone.Count(char.IsDigit);
        if (c.Telefone.Length > 14) throw new RegraException("Telefone deve ter no máximo 14 caracteres.");
        if (!Regex.IsMatch(c.Telefone, @"^[0-9()\-\s]+$") || digitos < 10 || digitos > 11)
            throw new RegraException("Telefone inválido. Use DDD + número, ex.: (54)99999-9999.");
    }
}
