using SistemaVendas.Views;

namespace SistemaVendas;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rotas: permitem navegar com Shell.Current.GoToAsync("NomeDaPagina")

        Routing.RegisterRoute(nameof(ClientesPage), typeof(ClientesPage));
        Routing.RegisterRoute(nameof(ClienteFormPage), typeof(ClienteFormPage));
        Routing.RegisterRoute(nameof(ProdutosPage), typeof(ProdutosPage));
        Routing.RegisterRoute(nameof(ProdutoFormPage), typeof(ProdutoFormPage));
        Routing.RegisterRoute(nameof(ComprasPage), typeof(ComprasPage));
        Routing.RegisterRoute(nameof(CompraFormPage), typeof(CompraFormPage));
    }
}
