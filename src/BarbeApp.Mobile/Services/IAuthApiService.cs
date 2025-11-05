using BarbeApp.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Mobile.Services
{
    
    public interface IAuthApiService
    {
        
        Task<AuthResponseModel> LoginAsync(LoginRequestModel request);
        Task<AuthResponseModel> RegisterAsync(RegisterRequestModel request);

        
        Task SaveTokenAsync(string token);
        Task<string> GetTokenAsync();
    }
}
