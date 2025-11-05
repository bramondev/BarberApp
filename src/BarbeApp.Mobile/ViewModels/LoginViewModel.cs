using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BarbeApp.Mobile.Models;
using BarbeApp.Mobile.Services;
using System;
using Microsoft.Maui.Controls;

namespace BarbeApp.Mobile.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IAuthApiService _authService;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _password;

        public LoginViewModel(IAuthApiService authService)
        {
            _authService = authService;
            Title = "Login";
        }

        [RelayCommand]
        private async Task PerformLogin()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var request = new LoginRequestModel { Email = Email, Password = Password };
                var response = await _authService.LoginAsync(request);

                if (response.IsSuccess && !string.IsNullOrEmpty(response.Token))
                {
                    
                    await Shell.Current.GoToAsync("//MainPage");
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

        [RelayCommand]
        private async Task GoToRegister()
        {
            
            await Shell.Current.GoToAsync("//RegisterPage");
        }
    }
}
