using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.LoginAsync(loginDTO, ct));
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.RegisterAsync(registerDTO, ct));
        }

        [HttpGet("mailExists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery, EmailAddress] string email, CancellationToken ct)
        {
            var res = await _authenticationService.CheckEmailExistsAsync(email , ct);
            return ToActionResult(res);
        }


        [HttpGet("currentUser")]
        [Authorize]
        public async Task<ActionResult<UserDTO>> GetCurrentUser(CancellationToken ct)
        {
            var res = await _authenticationService.GetCurrentUserAsync(GetEmailFromToken(), ct);
            return ToActionResult(res);
        }


        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDTO>> GetCurrentUserAddress(CancellationToken ct)
        {
            var res = await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct);
            return ToActionResult(res);
        }
        
        
        [HttpPut("address")]
        [Authorize]
        public async Task<ActionResult<AddressDTO>> UpdateUserAddressAsync(AddressDTO addressDTO ,CancellationToken ct)
        {
            var result = await _authenticationService.UpsertUserAddressAsync(GetEmailFromToken(),addressDTO,ct);
            return ToActionResult(result);
        }
    
        
       
    }
}
