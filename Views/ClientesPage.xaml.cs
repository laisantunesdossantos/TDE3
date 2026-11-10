using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

public partial class ClientesPage : ContentPage
{
    private readonly ClienteService _service;

    public ClientesPage(ClienteService service)
    {
        InitializeComponent();
        _service = service;
    }

    // Recarrega a lista sempre que a tela aparece (ex.: ao voltar do formulário)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    private Task Carregar() => Ui.Executar(this, async () =>
        lista.ItemsSource = await _service.Buscar(busca.Text));

    private async void OnBusca(object sender, TextChangedEventArgs e) => await Carregar();

    private async void OnNovo(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync($"{nameof(ClienteFormPage)}?codigo=0");

    // Ao tocar num cliente, abre o formulário passando o código pela rota
    private async void OnSelecionar(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Cliente c) return;
        lista.SelectedItem = null;
        await Shell.Current.GoToAsync($"{nameof(ClienteFormPage)}?codigo={c.CodigoCliente}");
    }
}
