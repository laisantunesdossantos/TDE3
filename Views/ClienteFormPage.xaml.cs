using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

public partial class ClienteFormPage : ContentPage, IQueryAttributable
{
    private readonly ClienteService _service;
    private Cliente _cliente = new();

    public ClienteFormPage(ClienteService service)
    {
        InitializeComponent();
        _service = service;
    }

    // Recebe o código vindo da lista. 0 = novo cliente; outro valor = edição
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int codigo = Convert.ToInt32(query["codigo"]);
        if (codigo == 0) return;

        await Ui.Executar(this, async () =>
        {
            _cliente = await _service.Obter(codigo) ?? throw new RegraException("Cliente não encontrado.");
            lblCodigo.Text = $"Cliente nº {_cliente.CodigoCliente}";
            txtNome.Text = _cliente.Nome;
            txtRG.Text = _cliente.RG.ToString();
            txtTelefone.Text = _cliente.Telefone;
            btnExcluir.IsVisible = true;
        });
    }

    // Copia os campos da tela para o objeto e manda o service salvar
    private async void OnSalvar(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        _cliente.Nome = txtNome.Text ?? "";
        _cliente.RG = Ui.LerLong(txtRG.Text, "RG");
        _cliente.Telefone = txtTelefone.Text ?? "";

        await _service.Salvar(_cliente);
        await DisplayAlert("Sucesso", "Cliente salvo.", "OK");
        await Shell.Current.GoToAsync("..");
    });

    private async void OnExcluir(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        if (!await Ui.Confirmar(this, $"Excluir o cliente {_cliente.Nome}?")) return;
        await _service.Excluir(_cliente.CodigoCliente);
        await Shell.Current.GoToAsync("..");
    });
}
