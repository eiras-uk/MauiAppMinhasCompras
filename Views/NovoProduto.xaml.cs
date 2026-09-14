using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views
{
    public partial class NovoProduto : ContentPage
    {
        public NovoProduto()
        {
            InitializeComponent();
        }

        private async void SalvarProduto(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescricao.Text))
                {
                    await DisplayAlertAsync(
                        "Atenção",
                        "Digite a descrição do produto.",
                        "OK");

                    return;
                }

                if (pickerCategoria.SelectedItem == null)
                {
                    await DisplayAlertAsync(
                        "Atenção",
                        "Selecione uma categoria.",
                        "OK");

                    return;
                }

                if (!double.TryParse(
                        txtQuantidade.Text,
                        out double quantidade))
                {
                    await DisplayAlertAsync(
                        "Atenção",
                        "Digite uma quantidade válida.",
                        "OK");

                    return;
                }

                if (!double.TryParse(
                        txtPreco.Text,
                        out double preco))
                {
                    await DisplayAlertAsync(
                        "Atenção",
                        "Digite um preço válido.",
                        "OK");

                    return;
                }

                Produto produto = new Produto
                {
                    Descricao = txtDescricao.Text,
                    Categoria = pickerCategoria.SelectedItem.ToString(),
                    Quantidade = quantidade,
                    Preco = preco
                };

                await App.Db.Insert(produto);

                await DisplayAlertAsync(
                    "Sucesso",
                    "Produto cadastrado com sucesso.",
                    "OK");

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Ops",
                    ex.Message,
                    "OK");
            }
        }
    }
}