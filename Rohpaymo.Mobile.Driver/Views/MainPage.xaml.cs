using Rohpaymo.Mobile.Driver.ViewModels;

namespace Rohpaymo.Mobile.Driver.Views;

public partial class DriverMainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public DriverMainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var token = await SecureStorage.Default.GetAsync("auth_token");
        if (!string.IsNullOrEmpty(token))
        {
            await _viewModel.InitializeAsync(token);
        }
    }
}
