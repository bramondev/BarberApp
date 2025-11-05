using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Application.DTOs
{
    public class LoginRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequestDto : LoginRequestDto
    {
        public string Nome { get; set; }
        public string Telefone { get; set; }
        public string Role { get; set; } = "Cliente"; 

    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; }
        public string Message { get; set; }
        public DateTime? Expiration { get; set; }
    }
}
