using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class NovoProduto : ContentPage
{
    private SQLiteDatabaseHelper _database;

    public NovoProduto()
    {
        InitializeComponent();
        _database = new SQLiteDatabaseHelper();
    }

    private async void SalvarProduto(object sender, EventArgs e)
    {
        Produto produto = new Produto
        {
            Descricao = txtDescricao.Text,
            Quantidade = double.Parse(txtQuantidade.Text),
            Preco = double.Parse(txtPreco.Text)
        };

        _database.Insert(produto);

        await DisplayAlert("Sucesso", "Produto salvo!", "OK");

        await Navigation.PopAsync();
    }
}