using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Contracts
{
    public interface IAuthenticationService
    {
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO, CancellationToken ct);
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO, CancellationToken ct);
        Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default);

        Task<Result<UserDTO>> GetCurrentUserAsync(string email , CancellationToken ct = default);

        Task<Result<AddressDTO>> GetUserAddressAsync(string email , CancellationToken ct = default);

        Task<Result<AddressDTO>> UpsertUserAddressAsync(string email,AddressDTO addressDTO ,CancellationToken ct = default);

    }
}
