using MauiAppMinhasCompras.Helpers;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    private SQLiteDatabaseHelper _database;

    public ListaProduto()
    {
        InitializeComponent();
        _database = new SQLiteDatabaseHelper();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        listaProdutos.ItemsSource = _database.GetAll();
    }

    private async void ProdutoSelecionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        Produto produto = (Produto)e.CurrentSelection[0];

        await Shell.Current.Navigation.PushAsync(new EditarProduto(produto));

        listaProdutos.SelectedItem = null;
    }
}