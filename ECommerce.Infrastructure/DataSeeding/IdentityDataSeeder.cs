using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Identity.Data;
using ECommerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataSeeder> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                {
                    _logger.LogInformation("Applying identity migrations...");
                    await _dbContext.Database.MigrateAsync(ct);
                    _logger.LogInformation("Identity migrations applied successfully.");
                }

                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    foreach (var roleName in new[] { "SuperAdmin", "Admin" })
                    {
                        var roleRes = await _roleManager.CreateAsync(new IdentityRole(roleName));
                        if (!roleRes.Succeeded)
                        {
                            _logger.LogError("Failed to create role {Role}: {Errors}", roleName, string.Join(", ", roleRes.Errors.Select(e => e.Description)));
                        }
                    }
                }

                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var superAdminUser = new ApplicationUser
                    {
                        DisplayName = "Super Admin",
                        UserName = "superadmin",
                        PhoneNumber = "123456",
                        Email = "superadmin@example.com",
                        FirstName = "Super",
                        LastName = "Admin"
                    };
                    var createRes = await _userManager.CreateAsync(superAdminUser, "P@ssw0rd!");
                    if (!createRes.Succeeded)
                    {
                        _logger.LogError("Failed to create SuperAdmin user: {Errors}", string.Join(", ", createRes.Errors.Select(e => e.Description)));
                        return;
                    }

                    var roleRes = await _userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                    if (!roleRes.Succeeded)
                    {
                        _logger.LogError("Failed to add SuperAdmin user to the SuperAdmin role: {Errors}", string.Join(", ", roleRes.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding identity data.");
            }
        }
    }
}
