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
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.EmailExistsAsync(email,ct);
        }

        public async Task<Result<UserDTO>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userRes = await _identityService.FindUserByEmailAsync(email, ct);
            if (!userRes.IsSuccess) return Result<UserDTO>.Fail(userRes.Errors);
            var user = userRes.Data;
            var roleResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!roleResult.IsSuccess) return Result<UserDTO>.Fail(roleResult.Errors);
            var roles = roleResult.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.Username, roles);
            return Result<UserDTO>.Ok(new UserDTO()
            {
                Email = email,
                DisplayName = user.DisplayName,
                Token = token
            });
        }

        public async Task<Result<AddressDTO>> GetUserAddressAsync(string email , CancellationToken ct=default)
        {
            return await _identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO, CancellationToken ct)
        {
            var invalidCredentials = Error.InvalidCredentials("Auth.InvalidCredentials", "Invalid email or password.");

            var userRes = await _identityService.FindUserByEmailAsync(loginDTO.Email, ct);
            if (!userRes.IsSuccess) return Result<UserDTO>.Fail(invalidCredentials);

            var passwordRes = await _identityService.CheckPasswordAsync(loginDTO.Email, loginDTO.Password, ct);
            if (!passwordRes.IsSuccess || !passwordRes.Data) return Result<UserDTO>.Fail(invalidCredentials);

            var user = userRes.Data;
            var roleResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!roleResult.IsSuccess) return Result<UserDTO>.Fail(invalidCredentials);
            var roles = roleResult.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.Username, roles);



            return Result<UserDTO>.Ok(new UserDTO()
            {
                Email = userRes.Data.Email,
                DisplayName = userRes.Data.DisplayName,
                Token = token
            });
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO, CancellationToken ct)
        {
            var userResult = await _identityService.CreateUserAsync(registerDTO, ct);
            if (!userResult.IsSuccess)
            {
                return Result<UserDTO>.Fail(userResult.Errors);
            }

            var user = userResult.Data;
            var roleResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!roleResult.IsSuccess) return Result<UserDTO>.Fail(roleResult.Errors);
            var roles = roleResult.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.Username, roles);
            return Result<UserDTO>.Ok(new UserDTO()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token
            });
        }

        public async Task<Result<AddressDTO>> UpsertUserAddressAsync(string email, AddressDTO addressDTO, CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertAddressByEmailAsync(email, addressDTO,ct);
        }
    }
}
