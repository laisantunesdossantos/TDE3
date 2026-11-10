using SistemaVendas.Models;
using SistemaVendas.Services;

namespace SistemaVendas.Views;

// Compra nova: os itens ficam em memória e tudo é gravado junto ao registrar.
// Compra existente: cada operação de item vai direto para o banco.
public partial class CompraFormPage : ContentPage, IQueryAttributable
{
    private readonly CompraService _compras;
    private readonly ClienteService _clientes;
    private readonly ProdutoService _produtos;

    private Compra _compra = new();
    private bool Nova => _compra.CodigoCompra == 0;
    private readonly List<ItemCompra> _itensLocais = new();
    private ItemCompra? _itemEditando;

    public CompraFormPage(CompraService compras, ClienteService clientes, ProdutoService produtos)
    {
        InitializeComponent();
        _compras = compras;
        _clientes = clientes;
        _produtos = produtos;
        dpData.MaximumDate = DateTime.Today;
        dpData.Date = DateTime.Today;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int codigo = Convert.ToInt32(query["codigo"]);

        await Ui.Executar(this, async () =>
        {
            pkCliente.ItemsSource = await _clientes.Buscar(null);
            await CarregarProdutos();

            if (codigo != 0)
            {
                _compra = await _compras.Obter(codigo) ?? throw new RegraException("Compra não encontrada.");
                lblTitulo.Text = $"Compra nº {_compra.CodigoCompra}";
                btnSalvar.Text = "Salvar alterações";
                btnExcluir.IsVisible = true;
                pkCliente.SelectedItem = ((List<Cliente>)pkCliente.ItemsSource)
                    .FirstOrDefault(c => c.CodigoCliente == _compra.CodigoCliente);
                dpData.Date = _compra.DataCompra;
            }
            AtualizarItens();
        });
    }

    private async Task CarregarProdutos() =>
        pkProduto.ItemsSource = await _produtos.Buscar(null);

    private List<ItemCompra> ItensAtuais => Nova ? _itensLocais : _compra.Itens;

    private void AtualizarItens()
    {
        listaItens.ItemsSource = null;
        listaItens.ItemsSource = ItensAtuais.ToList();
        decimal total = Nova ? _itensLocais.Sum(i => i.ValorParcial) : _compra.ValorTotal;
        lblTotal.Text = $"Total: R$ {Ui.Moeda(total)}";
        LimparEditorItem();
    }

    private void LimparEditorItem()
    {
        _itemEditando = null;
        pkProduto.SelectedItem = null;
        txtQtd.Text = "";
        lblItem.Text = "Adicionar item";
        btnItem.Text = "Adicionar";
        btnCancelarItem.IsVisible = false;
        btnRemoverItem.IsVisible = false;
    }

    private async Task RecarregarCompra()
    {
        _compra = await _compras.Obter(_compra.CodigoCompra) ?? throw new RegraException("Compra não encontrada.");
        await CarregarProdutos();
        AtualizarItens();
    }

    // ---------- Itens ----------

    private void OnSelecionarItem(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ItemCompra item) return;
        listaItens.SelectedItem = null;

        _itemEditando = item;
        pkProduto.SelectedItem = ((List<Produto>)pkProduto.ItemsSource)
            .FirstOrDefault(p => p.CodigoProduto == item.CodigoProduto);
        txtQtd.Text = item.Quantidade.ToString();
        lblItem.Text = Nova ? "Editar item" : $"Editar item nº {item.CodigoItem}";
        btnItem.Text = "Atualizar";
        btnCancelarItem.IsVisible = true;
        btnRemoverItem.IsVisible = true;
    }

    private void OnCancelarItem(object sender, EventArgs e) => LimparEditorItem();

    // Botão Adicionar/Atualizar item
    private async void OnItem(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        var produto = pkProduto.SelectedItem as Produto
                      ?? throw new RegraException("Selecione um produto.");
        int qtd = Ui.LerInt(txtQtd.Text, "Quantidade");

        // Compra nova: item fica só na lista em memória até registrar a compra
        if (Nova)
        {
            var item = _itemEditando ?? new ItemCompra();
            item.CodigoProduto = produto.CodigoProduto;
            item.Produto = produto;
            item.Quantidade = qtd;
            item.ValorParcial = produto.Preco * qtd; // prévia; o serviço recalcula ao gravar
            if (_itemEditando == null) _itensLocais.Add(item);
            AtualizarItens();
            return;
        }

        // Compra existente: grava o item direto no banco
        var dados = new ItemCompra
        {
            CodigoItem = _itemEditando?.CodigoItem ?? 0,
            CodigoCompra = _compra.CodigoCompra,
            CodigoProduto = produto.CodigoProduto,
            Quantidade = qtd
        };

        if (_itemEditando == null) await _compras.IncluirItem(dados);
        else await _compras.AlterarItem(dados);
        await RecarregarCompra();
    });

    private async void OnRemoverItem(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        if (_itemEditando == null) return;

        if (Nova)
        {
            _itensLocais.Remove(_itemEditando);
            AtualizarItens();
            return;
        }

        if (!await Ui.Confirmar(this, "Remover este item? O estoque será devolvido.")) return;
        await _compras.ExcluirItem(_itemEditando.CodigoItem);
        await RecarregarCompra();
    });

    // ---------- Compra ----------

    // Registrar (compra nova) ou salvar alterações de cliente/data
    private async void OnSalvar(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        _compra.CodigoCliente = (pkCliente.SelectedItem as Cliente)?.CodigoCliente ?? 0;
        _compra.DataCompra = dpData.Date;

        if (Nova) await _compras.Incluir(_compra, _itensLocais);
        else await _compras.AlterarCabecalho(_compra);

        await DisplayAlert("Sucesso", "Compra salva.", "OK");
        await Shell.Current.GoToAsync("..");
    });

    private async void OnExcluir(object sender, EventArgs e) => await Ui.Executar(this, async () =>
    {
        if (!await Ui.Confirmar(this, "Excluir esta compra e todos os seus itens? O estoque será devolvido.")) return;
        await _compras.Excluir(_compra.CodigoCompra);
        await Shell.Current.GoToAsync("..");
    });
}
