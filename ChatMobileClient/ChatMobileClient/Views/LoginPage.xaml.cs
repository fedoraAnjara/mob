using ChatMobileClient.Services;
using Microsoft.Maui.Controls;
using ChatMobileClient.Views;

namespace ChatClient.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly ApiService _api;

        public LoginPage()
        {
            InitializeComponent();
            _api = new ApiService();
        }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {
            var user = await _api.Login(UsernameEntry.Text, PasswordEntry.Text);
            if (user != null)
            {

                await Navigation.PushAsync(new ChatPage(user));
            }
            else
            {
                LoginStatusLabel.Text = "Login échoué";
            }
        }
    }
}
