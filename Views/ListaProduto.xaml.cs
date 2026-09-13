using System.Collections.ObjectModel;
using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views
{
    public partial class ListaProduto : ContentPage
    {
        private ObservableCollection<Produto> produtos =
            new ObservableCollection<Produto>();

        public ListaProduto()
        {
            InitializeComponent();

            listaProdutos.ItemsSource = produtos;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CarregarProdutos();
        }

        private async Task CarregarProdutos()
        {
            try
            {
                List<Produto> lista =
                    await App.Db.GetAll();

                produtos.Clear();

                foreach (Produto produto in lista)
                {
                    produtos.Add(produto);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Ops",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnSearchTextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            try
            {
                string texto = e.NewTextValue ?? string.Empty;

                List<Produto> resultados;

                if (string.IsNullOrWhiteSpace(texto))
                {
                    resultados = await App.Db.GetAll();
                }
                else
                {
                    resultados = await App.Db.Search(texto);
                }

                produtos.Clear();

                foreach (Produto produto in resultados)
                {
                    produtos.Add(produto);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Ops",
                    ex.Message,
                    "OK");
            }
        }

        private async void ProdutoSelecionado(
            object sender,
            SelectionChangedEventArgs e)
        {
            try
            {
                if (e.CurrentSelection.Count == 0)
                    return;

                Produto produto =
                    (Produto)e.CurrentSelection[0];

                listaProdutos.SelectedItem = null;

                await Navigation.PushAsync(
                    new EditarProduto(produto));
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Ops",
                    ex.Message,
                    "OK");
            }
        }
    }
}