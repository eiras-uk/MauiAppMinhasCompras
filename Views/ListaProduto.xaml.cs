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
            await FiltrarProdutos();
        }
        private async void OnCategoriaChanged(
            object sender,
            EventArgs e)
        {
            await FiltrarProdutos();
        }
        private async Task FiltrarProdutos()
        {
            try
            {
                List<Produto> resultados =
                    await App.Db.GetAll();

                string texto =
                    searchBar.Text ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    resultados = resultados
                        .Where(p => p.Descricao
                            .Contains(
                                texto,
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                string categoria =
                    pickerFiltroCategoria.SelectedItem?.ToString()
                    ?? "Todas";

                if (categoria != "Todas")
                {
                    resultados = resultados
                        .Where(p => p.Categoria == categoria)
                        .ToList();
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