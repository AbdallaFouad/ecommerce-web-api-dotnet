using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;

        public AuthenticationService(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO, CancellationToken ct)
        {
            // Same error for an unknown email and a wrong password, so login does not reveal which emails exist.
            var invalidCredentials = Error.InvalidCredentials("Auth.InvalidCredentials", "Invalid email or password.");

            var userRes = await _identityService.FindUserByEmailAsync(loginDTO.Email, ct);
            if (!userRes.IsSuccess) return Result<UserDTO>.Fail(invalidCredentials);

            var passwordRes = await _identityService.CheckPasswordAsync(loginDTO.Email, loginDTO.Password, ct);
            if (!passwordRes.IsSuccess || !passwordRes.Data) return Result<UserDTO>.Fail(invalidCredentials);

            return Result<UserDTO>.Ok(new UserDTO()
            {
                Email = userRes.Data.Email,
                DisplayName = userRes.Data.DisplayName,
                Token = "Token"
            });
        }
    }
}
