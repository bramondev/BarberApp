using BarbeApp.Application.Abstractions;
using BarbeApp.Application.DTOs;
using BarbeApp.Domain.Entities;
using BarbeApp.Domain.Exceptions;
using BarbeApp.Domain.Interfaces;
using BarbeApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IAgendamentoRepository _agendamentoRepository; 

        public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, IAgendamentoRepository agendamentoRepository)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _agendamentoRepository = agendamentoRepository;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Credenciais inválidas." };
            }

            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? "Cliente")
                
            };

            var token = _tokenService.GenerateToken(claims);
            return new AuthResponseDto { IsSuccess = true, Token = token, Message = "Login efetuado com sucesso." };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            
            var identityUser = new ApplicationUser { UserName = request.Email, Email = request.Email };
            var result = await _userManager.CreateAsync(identityUser, request.Password);

            if (!result.Succeeded)
            {
                throw new DomainException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            
            var cliente = new Cliente(request.Nome, request.Email, request.Telefone, identityUser.Id);
            
            await _userManager.AddToRoleAsync(identityUser, request.Role);

            return await LoginAsync(new LoginRequestDto { Email = request.Email, Password = request.Password });
        }
    }
}
