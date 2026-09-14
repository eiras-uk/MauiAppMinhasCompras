using MauiAppMinhasCompras.Models;

namespace MauiAppMinhasCompras.Views
{
    public partial class EditarProduto : ContentPage
    {
        private Produto _produto;

        public EditarProduto(Produto produto)
        {
            InitializeComponent();

            _produto = produto;

            pickerCategoria.SelectedItem = produto.Categoria;

           
            txtDescricao.Text = produto.Descricao;
            txtQuantidade.Text = produto.Quantidade.ToString();
            txtPreco.Text = produto.Preco.ToString();
        }

        private async void AtualizarProduto(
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

            _produto.Descricao = txtDescricao.Text;
            _produto.Categoria = pickerCategoria.SelectedItem?.ToString();
            _produto.Quantidade = quantidade;
            _produto.Preco = preco;
            

            await App.Db.Update(_produto);

            await DisplayAlert(
                "Sucesso",
                "Produto atualizado!",
                "OK");

            await Navigation.PopAsync();
        }

        private async void ExcluirProduto(
            object sender,
            EventArgs e)
        {
            bool resposta = await DisplayAlert(
                "Excluir",
                $"Deseja realmente excluir {_produto.Descricao}?",
                "Sim",
                "Não");

            if (!resposta)
                return;

            await App.Db.Delete(_produto.Id);

            await DisplayAlert(
                "Sucesso",
                "Produto excluído!",
                "OK");

            await Navigation.PopAsync();
        }
    }
}