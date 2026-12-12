using AppUsuariosAPI.Models;

namespace AppUsuariosAPI.Views;

public partial class UserDetailPage : ContentPage
{
    public UserDetailPage(User user)
    {
        InitializeComponent();
        Title = user.FullName;
        NameLabel.Text = user.FullName; EmailLabel.Text = $"Correo: {user.email}"; PhoneLabel.Text = $"Teléfono: {user.phone}";
        if (!string.IsNullOrWhiteSpace(user.image)) UserImage.Source = ImageSource.FromUri(new Uri(user.image));
    }
}
