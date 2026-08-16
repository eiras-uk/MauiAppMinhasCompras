using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class EditarProduto : ContentPage
{
    private SQLiteDatabaseHelper _database;
    private Produto _produto;

    public EditarProduto(Produto produto)
    {
        InitializeComponent();

        _database = new SQLiteDatabaseHelper();
        _produto = produto;

        txtDescricao.Text = produto.Descricao;
        txtQuantidade.Text = produto.Quantidade.ToString();
        txtPreco.Text = produto.Preco.ToString();
    }

    private async void AtualizarProduto(object sender, EventArgs e)
    {
        _produto.Descricao = txtDescricao.Text;
        _produto.Quantidade = double.Parse(txtQuantidade.Text);
        _produto.Preco = double.Parse(txtPreco.Text);

        _database.Update(_produto);

        await DisplayAlert("Sucesso", "Produto atualizado!", "OK");

        await Navigation.PopAsync();
    }
    private async void ExcluirProduto(object sender, EventArgs e)
    {
        bool resposta = await DisplayAlert(
            "Excluir",
            "Deseja realmente excluir este produto?",
            "Sim",
            "Não");

        if (resposta)
        {
            _database.Delete(_produto);

            await DisplayAlert("Sucesso", "Produto excluído!", "OK");

            await Navigation.PopAsync();
        }
    }
}