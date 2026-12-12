using AppUsuariosAPI.Services;

namespace AppUsuariosAPI.Views;

public partial class LoginPage : ContentPage
{
    private readonly DummyJsonService _api = new();
    public LoginPage() { InitializeComponent(); }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var token = await SecureStorage.Default.GetAsync("accessToken");
        if (string.IsNullOrWhiteSpace(token)) return;
        try
        {
            var user = await _api.GetProfileAsync(token);
            await Navigation.PushAsync(new ProfilePage(_api, user));
        }
        catch { SecureStorage.Default.Remove("accessToken"); }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        { await DisplayAlert("Datos requeridos", "Escribe tu usuario y contraseña.", "Aceptar"); return; }
        LoginButton.IsEnabled = false; BusyIndicator.IsVisible = BusyIndicator.IsRunning = true;
        try
        {
            var result = await _api.LoginAsync(UsernameEntry.Text.Trim(), PasswordEntry.Text);
            if (string.IsNullOrWhiteSpace(result.accessToken)) throw new InvalidOperationException("El servidor no devolvió un token.");
            await SecureStorage.Default.SetAsync("accessToken", result.accessToken);
            var profile = await _api.GetProfileAsync(result.accessToken);
            await Navigation.PushAsync(new ProfilePage(_api, profile));
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or InvalidOperationException or HttpRequestException or TaskCanceledException)
        { await DisplayAlert("No se pudo iniciar sesión", ex.Message, "Aceptar"); }
        catch (Exception ex) { await DisplayAlert("Error", $"Ocurrió un problema: {ex.Message}", "Aceptar"); }
        finally { LoginButton.IsEnabled = true; BusyIndicator.IsRunning = BusyIndicator.IsVisible = false; }
    }
}
