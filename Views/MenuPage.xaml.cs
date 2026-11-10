namespace SistemaVendas.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage() => InitializeComponent();

    private async void OnClientes(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ClientesPage));
    private async void OnProdutos(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ProdutosPage));
    private async void OnCompras(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ComprasPage));
}
