using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SistemaVendas.Models;

[Table("ItemCompra")]
public class ItemCompra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoItem { get; set; }

    // FK para o produto vendido
    [ForeignKey(typeof(Produto)), NotNull]
    public int CodigoProduto { get; set; }

    // FK para a compra à qual o item pertence
    [ForeignKey(typeof(Compra)), NotNull]
    public int CodigoCompra { get; set; }

    [NotNull]
    public int Quantidade { get; set; }

    // Preço do produto no momento da venda x quantidade
    [NotNull]
    public decimal ValorParcial { get; set; }

    // Produto carregado junto com o item (não é coluna)
    [ManyToOne]
    public Produto? Produto { get; set; }

    [Ignore]
    public string Resumo => $"{Produto?.NomeProduto} x{Quantidade} = R$ {ValorParcial:N2}";
}
