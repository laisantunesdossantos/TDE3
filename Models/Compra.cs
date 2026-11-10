using SQLite;
using SQLiteNetExtensions.Attributes;

namespace SistemaVendas.Models;

[Table("Compra")]
public class Compra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCompra { get; set; }

    [NotNull]
    public DateTime DataCompra { get; set; } = DateTime.Today;

    // Calculado pelo serviço a partir dos itens; nunca digitado pelo usuário
    [NotNull]
    public decimal ValorTotal { get; set; }

    // Chave estrangeira: liga a compra a um cliente
    [ForeignKey(typeof(Cliente)), NotNull]
    public int CodigoCliente { get; set; }

    // Relacionamentos (SQLiteNetExtensions): não são colunas,
    // são preenchidos ao buscar a compra com GetWithChildren
    [ManyToOne] // muitas compras -> um cliente
    public Cliente? Cliente { get; set; }

    [OneToMany] // uma compra -> vários itens
    public List<ItemCompra> Itens { get; set; } = new();

    // Texto de resumo (não é coluna)
    [Ignore]
    public string Resumo => $"#{CodigoCompra} - {DataCompra:dd/MM/yyyy} - {Cliente?.Nome} - R$ {ValorTotal:N2}";
}
