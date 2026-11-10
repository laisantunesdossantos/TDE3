using SQLite;

namespace SistemaVendas.Models;

// Cada classe do Model vira uma tabela no SQLite.
// Os atributos [ ] definem as regras da coluna (chave, tamanho, obrigatório...).
[Table("Cliente")]
public class Cliente
{
    // Chave primária gerada automaticamente pelo banco
    [PrimaryKey, AutoIncrement]
    public int CodigoCliente { get; set; }

    [MaxLength(50), NotNull]
    public string Nome { get; set; } = string.Empty;

    // INT(10): long, pois um número de 10 dígitos não cabe em int
    [NotNull, Unique]
    public long RG { get; set; }

    [MaxLength(14), NotNull]
    public string Telefone { get; set; } = string.Empty;
}
