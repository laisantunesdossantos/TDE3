using SQLite;

namespace SistemaVendas.Models;

[Table("Produto")]
public class Produto
{
    [PrimaryKey, AutoIncrement]
    public int CodigoProduto { get; set; }

    [MaxLength(50), NotNull]
    public string NomeProduto { get; set; } = string.Empty;

    [MaxLength(50), NotNull]
    public string Tipo { get; set; } = string.Empty;

    [NotNull]
    public decimal Preco { get; set; }

    [NotNull]
    public int QtdEstoque { get; set; }

    // [Ignore] = não vira coluna; é só o texto mostrado no Picker da compra
    [Ignore]
    public string Resumo => $"{NomeProduto} | R$ {Preco:N2} | estoque {QtdEstoque}";
}
