using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<bool>.Fail(Error.NotFound("User.NotFound", $"User with email {email} was not found."));
            }
            else return Result<bool>.Ok(await _userManager.CheckPasswordAsync(user, password));
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDTO registerDTO, CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.PhoneNumber,
                DisplayName = registerDTO.DisplayName,
                UserName = registerDTO.Username
            };
            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email!, user.UserName!));
        }

        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return Result<bool>.Ok(await _userManager.FindByEmailAsync(email) is not null);
        }

        public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User.NotFound", $"User with email {email} was not found."));
            }
            else return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email!, user.UserName!));
        }

        public async Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress).FirstOrDefaultAsync(u => u.Email == email, ct);
            if (user?.UserAddress is null)
            {
                return Result<AddressDTO>.Fail(Error.NotFound("Address.NotFound", "Address not found."));
            }
            var userAddress = user.UserAddress;
            return Result<AddressDTO>.Ok(new AddressDTO()
            {
                FirstName = userAddress.FirstName,
                LastName = userAddress.LastName,
                City = userAddress.City,
                Street = userAddress.Street,
                Country = userAddress.Country

            });
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User.NotFound", $"User with email {email} was not found."));
            }
            var roles = await _userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }

        public async Task<Result<AddressDTO>> UpdateOrInsertAddressByEmailAsync(string email, AddressDTO addressDTO, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress).FirstOrDefaultAsync(u => u.Email == email, ct);
            if (user is null)
            {
                return Result<AddressDTO>.Fail(Error.NotFound("User.NotFound", $"User with email {email} was not found."));
            }
            if (user.UserAddress is null)
            {
                user.UserAddress = new Address()
                {
                    FirstName = addressDTO.FirstName,
                    LastName = addressDTO.LastName,
                    City = addressDTO.City,
                    Street = addressDTO.Street,
                    Country = addressDTO.Country
                };
            }
            else
            {
                user.UserAddress.FirstName = addressDTO.FirstName;
                user.UserAddress.LastName = addressDTO.LastName;
                user.UserAddress.City = addressDTO.City;
                user.UserAddress.Street = addressDTO.Street;
                user.UserAddress.Country = addressDTO.Country;
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded) 
            {
                return Result<AddressDTO>.Ok(addressDTO);
            }
            else
            {
                return Result<AddressDTO>.Fail(Error.Failure("Address.UpdateFailed", string.Join(';', result.Errors.Select(e => e.Description))));
            }
        }
    }
}
