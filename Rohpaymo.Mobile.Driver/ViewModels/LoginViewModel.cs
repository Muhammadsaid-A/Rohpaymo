using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Rohpaymo.Mobile.Driver.Services;
using Rohpaymo.Shared.Models;

namespace Rohpaymo.Mobile.Driver.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly ApiService _api;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private bool _isLoading;
    private string? _errorMessage;

    public LoginViewModel(ApiService api)
    {
        _api = api;
        LoginCommand = new Command(async () => await LoginAsync(), () => !IsLoading);
    }

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public ICommand LoginCommand { get; }

    public event Action<AuthResponseDto>? OnLoginSuccess;

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var result = await _api.LoginAsync(new LoginDto { Username = Username, Password = Password });
            if (result != null)
            {
                // Сохраняем токен
                await SecureStorage.Default.SetAsync("auth_token", result.Token);
                await SecureStorage.Default.SetAsync("user_id", result.UserId);
                OnLoginSuccess?.Invoke(result);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка входа. Проверьте логин и пароль.";
            System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
