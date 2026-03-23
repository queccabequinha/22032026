using MC.Models;
using System.Collections.ObjectModel;

namespace MC.Views;

public partial class ListaProduto : ContentPage
{
    ObservableCollection<Produto> lista = new ObservableCollection<Produto>();

    List<Produto> todosProdutos = new List<Produto>();

    public ListaProduto()
    {
        InitializeComponent();

        lst_produtos.ItemsSource = lista;
    }

    protected async override void OnAppearing()
    {
        todosProdutos = await App.Db.GetAll();

        lista.Clear();
        todosProdutos.ForEach(i => lista.Add(i));
    }

    private void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            Navigation.PushAsync(new Views.NovoProduto());
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }
    void AplicarFiltro()
    {
        string texto = txt_search.Text?.ToLower() ?? "";
        string categoria = pickerCategoria.SelectedItem?.ToString() ?? "Todos";

        lista.Clear();

        var filtrados = todosProdutos.Where(p =>
            p.Descricao.ToLower().Contains(texto) &&
            (categoria == "Todos" || p.Categoria == categoria)
        ).ToList();

        filtrados.ForEach(i => lista.Add(i));
    }
    private void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        AplicarFiltro();
    }
    private void OnCategoriaChanged(object sender, EventArgs e)
    {
        AplicarFiltro();
    }
    private void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {
        double soma = lista.Sum(i => i.Total);

        string msg = $"O total é {soma:C}";

        DisplayAlert("Total dos Produtos", msg, "OK");
    }
    private void ToolbarItem_Clicked_2(object sender, EventArgs e)
    {
        MostrarTotalPorCategoria();
    }
    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem selecionado = sender as MenuItem;

            Produto p = selecionado.BindingContext as Produto;

            bool confirm = await DisplayAlert(
                "Tem Certeza?", $"Remover {p.Descricao}?", "Sim", "Não");

            if (confirm)
            {
                await App.Db.Delete(p.Id);
                lista.Remove(p);
                todosProdutos.Remove(p); 
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void lst_produtos_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        try
        {
            Produto p = e.SelectedItem as Produto;

            Navigation.PushAsync(new Views.EditarProduto
            {
                BindingContext = p,
            });
        }
        catch (Exception ex)
        {
            DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void MostrarTotalPorCategoria()
    {
        var relatorio = lista
            .GroupBy(p => p.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(p => p.Total)
            })
            .ToList();

        string msg = "";

        foreach (var item in relatorio)
        {
            msg += $"{item.Categoria}: {item.Total:C}\n";
        }

        await DisplayAlert("Total por Categoria", msg, "OK");
    }
}