using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Mobile.Models
{
    
    public class LoginRequestModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

   
    public class RegisterRequestModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    
    public class AuthResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; }
        public string Message { get; set; }
        public DateTime? Expiration { get; set; }
    }
}
