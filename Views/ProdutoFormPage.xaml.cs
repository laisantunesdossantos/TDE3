using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

public partial class ProdutoFormPage : ContentPage, IQueryAttributable
{
    private readonly ProdutoService _service;
    private Produto _produto = new();

    public ProdutoFormPage(ProdutoService service)
    {
        InitializeComponent();
        _service = service;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int codigo = Convert.ToInt32(query["codigo"]);
        if (codigo == 0) return;

        await Ui.Executar(this, async () =>
        {
            _produto = await _service.Obter(codigo) ?? throw new RegraException("Produto não encontrado.");
            lblCodigo.Text = $"Produto nº {_produto.CodigoProduto}";
            txtNome.Text = _produto.NomeProduto;
            txtTipo.Text = _produto.Tipo;
            txtPreco.Text = Ui.Moeda(_produto.Preco);
            txtEstoque.Text = _produto.QtdEstoque.ToString();
            btnExcluir.IsVisible = true;
        });
    }

    private async void OnSalvar(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        _produto.NomeProduto = txtNome.Text ?? "";
        _produto.Tipo = txtTipo.Text ?? "";
        _produto.Preco = Ui.LerDecimal(txtPreco.Text, "Preço");
        _produto.QtdEstoque = Ui.LerInt(txtEstoque.Text, "Estoque");

        await _service.Salvar(_produto);
        await DisplayAlert("Sucesso", "Produto salvo.", "OK");
        await Shell.Current.GoToAsync("..");
    });

    private async void OnExcluir(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        if (!await Ui.Confirmar(this, $"Excluir o produto {_produto.NomeProduto}?")) return;
        await _service.Excluir(_produto.CodigoProduto);
        await Shell.Current.GoToAsync("..");
    });
}
