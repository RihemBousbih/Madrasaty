using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MadrasatyBackend.Domain.Constants;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Domain.Enums;
using MadrasatyBackend.Infrastructure.Identity.Entities;

namespace MadrasatyBackend.Infrastructure.Persistence.Seed;

public partial class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly MadrasatyBackendDbContext _context;
    private readonly UserManager<Member> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, MadrasatyBackendDbContext context, UserManager<Member> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _logger      = logger;
        _context     = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            if (_context.Database.IsRelational())
            {
                _logger.LogInformation("Applying pending migrations...");
                await _context.Database.MigrateAsync();
                _logger.LogInformation("Database migration completed successfully.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }


    public async Task SeedAsync()
    {
        try
        {
            if (!_context.Schools.Any())
                await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        //AddSchools(true);
        //_context.SaveChanges();

        //await SeedDefaultRolesAsync();
        //await SeedDefaultUsersAsync();
       // await SeedSampleDataAsync();
    }

    private async Task SeedDefaultRolesAsync()
    {
        var adminRole = await AddRole(GlobalConsts.AdminRoleName);

        await SeedDefaultRoleClaimsAsync(adminRole);
    }

    private async Task<ApplicationRole?> AddRole(string roleName)
    {
        if (await _roleManager.RoleExistsAsync(roleName))
        {
            return await _roleManager.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        }

        var role = new ApplicationRole { Name = roleName };

        await _roleManager.CreateAsync(role);
        return role;
    }

    private async Task SeedDefaultUsersAsync()
    {
        await AddUserAsync(
            GlobalConsts.AdminEmail,
            GlobalConsts.AdminFirstName,
            GlobalConsts.AdminLastName,
            GlobalConsts.DummyPassword,
            GlobalConsts.AdminRoleName
        );

        await AddUserAsync(
            "john@doe.com",
            "John",
            "Doe",
            GlobalConsts.DummyPassword,
            GlobalConsts.AdminRoleName
        );

        await AddUserAsync(
            "joe@super.com",
            "Super",
            "Joe",
            GlobalConsts.DummyPassword,
            GlobalConsts.AdminRoleName
        );
    }

    private async Task AddUserAsync(string email, string firstName, string lastName, string password, string roleName)
    {
        if (UserExists(email))
            return;

        var user      = new Member
        {
            SchoolId  = 1,
            UserName  = email,
            Email     = email,
            FirstName = firstName,
            LastName  = lastName
        };

        await _userManager.CreateAsync(user, password);
        await _userManager.AddToRolesAsync(user, new[] { roleName });
    }

    private bool UserExists(string userName)
    {
        return _userManager.Users.Any(u => u.UserName == userName);
    }

    private async Task SeedDefaultRoleClaimsAsync(ApplicationRole? adminRole)
    {
        if ((await _roleManager.GetClaimsAsync(adminRole!)).Any())
            return;

        var count = Enum.GetNames(typeof(Permission)).Length;

        // i = 1 because we need to skip Permissions.None
        for (int i = 1; i < count; i++)
        {
            await _roleManager.AddClaimAsync(
                adminRole!,
                new Claim(((Permission)i).ToString(), i.ToString()
            ));
        }
    }
}