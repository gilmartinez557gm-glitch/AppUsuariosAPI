using AppUsuariosAPI.Models;
using AppUsuariosAPI.Services;

namespace AppUsuariosAPI.Views;

public partial class ProfilePage : ContentPage
{
    private readonly DummyJsonService _api;
    public ProfilePage(DummyJsonService api, User user)
    {
        InitializeComponent(); _api = api;
        NameLabel.Text = user.FullName; EmailLabel.Text = user.email;
        if (!string.IsNullOrWhiteSpace(user.image)) ProfileImage.Source = ImageSource.FromUri(new Uri(user.image));
    }

    private async void OnPhotoClicked(object sender, EventArgs e)
    {
        try
        {
            var choice = await DisplayActionSheet("Foto de perfil", "Cancelar", null, "Tomar foto", "Elegir de galería");
            FileResult? photo = choice switch
            {
                "Tomar foto" when MediaPicker.Default.IsCaptureSupported => await MediaPicker.Default.CapturePhotoAsync(),
                "Elegir de galería" => await MediaPicker.Default.PickPhotoAsync(),
                "Tomar foto" => throw new FeatureNotSupportedException("Este dispositivo no admite tomar fotos."),
                _ => null
            };
            if (photo is not null) ProfileImage.Source = ImageSource.FromFile(photo.FullPath);
        }
        catch (PermissionException) { await DisplayAlert("Permiso requerido", "Permite el acceso a la cámara o galería en la configuración del dispositivo.", "Aceptar"); }
        catch (Exception ex) when (ex is FeatureNotSupportedException or IOException) { await DisplayAlert("No se pudo obtener la foto", ex.Message, "Aceptar"); }
    }

    private async void OnLocationClicked(object sender, EventArgs e)
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted) status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted) { await DisplayAlert("Permiso denegado", "Se necesita permiso de ubicación para obtener tus coordenadas.", "Aceptar"); return; }
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
            LocationLabel.Text = location is null ? "No se pudo determinar la ubicación." : $"Latitud: {location.Latitude:F6}\nLongitud: {location.Longitude:F6}";
        }
        catch (FeatureNotEnabledException) { await DisplayAlert("Ubicación desactivada", "Activa la ubicación del dispositivo e inténtalo de nuevo.", "Aceptar"); }
        catch (PermissionException) { await DisplayAlert("Permiso denegado", "No se concedió permiso de ubicación.", "Aceptar"); }
        catch (Exception ex) { await DisplayAlert("Error de ubicación", ex.Message, "Aceptar"); }
    }

    private async void OnUsersClicked(object sender, EventArgs e) => await Navigation.PushAsync(new UsersPage(_api));
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        SecureStorage.Default.Remove("accessToken");
        await Navigation.PopToRootAsync();
    }
}
