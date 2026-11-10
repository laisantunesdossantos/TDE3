using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

public partial class ComprasPage : ContentPage
{
    private readonly CompraService _service;

    public ComprasPage(CompraService service)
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
        lista.ItemsSource = await _service.Listar());

    private async void OnRefresh(object sender, EventArgs e)
    {
        await Carregar();
        refresh.IsRefreshing = false;
    }

    private async void OnNova(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"{nameof(CompraFormPage)}?codigo=0");

    private async void OnSelecionar(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Compra c) return;
        lista.SelectedItem = null;
        await Shell.Current.GoToAsync($"{nameof(CompraFormPage)}?codigo={c.CodigoCompra}");
    }
}
