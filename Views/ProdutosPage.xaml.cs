using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

public partial class ProdutosPage : ContentPage
{
    private readonly ProdutoService _service;

    public ProdutosPage(ProdutoService service)
    {
        InitializeComponent();
        _service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    private Task Carregar() => Ui.Executar(this, async () =>
        lista.ItemsSource = await _service.Buscar(busca.Text));

    private async void OnBusca(object sender, TextChangedEventArgs e) => await Carregar();

    private async void OnNovo(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"{nameof(ProdutoFormPage)}?codigo=0");

    private async void OnSelecionar(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Produto p) return;
        lista.SelectedItem = null;
        await Shell.Current.GoToAsync($"{nameof(ProdutoFormPage)}?codigo={p.CodigoProduto}");
    }
}
