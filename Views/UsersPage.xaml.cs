using AppUsuariosAPI.Models;
using AppUsuariosAPI.Services;

namespace AppUsuariosAPI.Views;

public partial class UsersPage : ContentPage
{
    private readonly DummyJsonService _api;
    public UsersPage(DummyJsonService api) { InitializeComponent(); _api = api; }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { var users = await _api.GetUsersAsync(); UsersCollection.ItemsSource = users; StatusLabel.IsVisible = false; }
        catch (Exception ex) { StatusLabel.Text = ex.Message; await DisplayAlert("No se pudo cargar usuarios", ex.Message, "Aceptar"); }
    }
    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not User user) return;
        UsersCollection.SelectedItem = null;
        await Navigation.PushAsync(new UserDetailPage(user));
    }
}
