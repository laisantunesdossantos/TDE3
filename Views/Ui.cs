using System.Globalization;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

// Utilidades comuns às telas: tratamento de erro e conversão de campos
public static class Ui
{
    private static readonly CultureInfo Br = new("pt-BR");

    // Executa uma ação da tela e mostra um alerta se der erro.
    // Evita repetir try/catch em todos os botões.
    public static async Task Executar(Page pagina, Func<Task> acao)
    {
        try
        {
            await acao();
        }
        catch (RegraException ex)
        {
            await pagina.DisplayAlert("Atenção", ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await pagina.DisplayAlert("Erro", "Falha inesperada: " + ex.Message, "OK");
        }
    }

    public static async Task<bool> Confirmar(Page pagina, string pergunta) =>
        await pagina.DisplayAlert("Confirmação", pergunta, "Sim", "Não");

    public static long LerLong(string? texto, string campo)
    {
        if (!long.TryParse(texto?.Trim(), out var v))
            throw new RegraException($"{campo} deve conter apenas números.");
        return v;
    }

    public static int LerInt(string? texto, string campo)
    {
        if (!int.TryParse(texto?.Trim(), out var v))
            throw new RegraException($"{campo} deve ser um número inteiro.");
        return v;
    }

    // Aceita "12,50" ou "12.50"
    public static decimal LerDecimal(string? texto, string campo)
    {
        var t = (texto ?? "").Trim().Replace('.', ',');
        if (!decimal.TryParse(t, NumberStyles.Number, Br, out var v))
            throw new RegraException($"{campo} deve ser um valor numérico (ex.: 12,50).");
        return v;
    }

    public static string Moeda(decimal valor) => valor.ToString("N2", Br);
}
