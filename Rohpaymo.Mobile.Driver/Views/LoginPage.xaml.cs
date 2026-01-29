using Rohpaymo.Mobile.Driver.ViewModels;

namespace Rohpaymo.Mobile.Driver.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.OnLoginSuccess += async (result) =>
        {
            await Shell.Current.GoToAsync("//main");
        };
    }
}
