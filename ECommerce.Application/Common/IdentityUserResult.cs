using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common
{
    public class IdentityUserResult
    {
        public IdentityUserResult(string id, string displayName, string email, string username)
        {
            Id = id;
            DisplayName = displayName;
            Email = email;
            Username = username;
        }

        public string Id { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Username { get; set; } = default!;

    }
}
