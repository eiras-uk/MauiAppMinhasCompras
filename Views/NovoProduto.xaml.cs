using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views
{
    public partial class NovoProduto : ContentPage
    {
        public NovoProduto()
        {
            InitializeComponent();
        }

        private async void SalvarProduto(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                await DisplayAlert(
                    "Atenção",
                    "Digite a descrição do produto.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txtQuantidade.Text,
                    out double quantidade))
            {
                await DisplayAlert(
                    "Atenção",
                    "Digite uma quantidade válida.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                    txtPreco.Text,
                    out double preco))
            {
                await DisplayAlert(
                    "Atenção",
                    "Digite um preço válido.",
                    "OK");

                return;
            }

            Produto produto = new Produto
            {
                Descricao = txtDescricao.Text,
                Quantidade = quantidade,
                Preco = preco
            };

            await App.Db.Insert(produto);

            await DisplayAlert(
                "Sucesso",
                "Produto salvo!",
                "OK");

            await Navigation.PopAsync();
        }
    }
}