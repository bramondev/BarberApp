using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BarbeApp.Mobile.Models;
using BarbeApp.Mobile.Services;
using sun.security.util;
using System.Threading.Tasks;

using com.sun.tools.javac.util;
using Microsoft.Maui.ApplicationModel.Communication;

namespace BarbeApp.Mobile.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        private readonly IAuthApiService _authService;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        public RegisterViewModel(IAuthApiService authService)
        {
            _authService = authService;
            Title = "Criar Conta";
        }

        [RelayCommand]
        private async Task PerformRegister()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var request = new RegisterRequestModel { Name = Name, Email = Email, Password = Password };
                var response = await _authService.RegisterAsync(request);

                if (response.IsSuccess)
                {
                    await Shell.Current.DisplayAlert("Sucesso", "Conta criada com sucesso! Faça login.", "OK");
                    // Volta para a página de Login após o registro
                    await Shell.Current.GoToAsync("//LoginPage");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Falha", response.Message, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Erro", $"Erro de conexão: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
