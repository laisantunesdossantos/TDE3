using SistemaVendas.Data;
using SistemaVendas.Services;
using SistemaVendas.Views;
using Microsoft.Extensions.Logging;

namespace SistemaVendas;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Injeção de dependência: o MAUI cria os objetos e entrega
        // para os construtores das páginas automaticamente.
        // Banco e serviços (uma instância para o app todo)
        builder.Services.AddSingleton<Banco>();
        builder.Services.AddSingleton<ClienteService>();
        builder.Services.AddSingleton<ProdutoService>();
        builder.Services.AddSingleton<CompraService>();

        // Páginas (nova instância a cada navegação)
        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ClienteFormPage>();
        builder.Services.AddTransient<ProdutosPage>();
        builder.Services.AddTransient<ProdutoFormPage>();
        builder.Services.AddTransient<ComprasPage>();
        builder.Services.AddTransient<CompraFormPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
