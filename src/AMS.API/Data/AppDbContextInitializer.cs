namespace AMS.API.Data;

public class AppDbContextInitializer(
    ILogger<AppDbContextInitializer> logger,
    AppDbContext _context, UserManager<AppUser> _userManager,
    RoleManager<IdentityRole> _roleManager)
{
    public async Task InitialiseAsync()
    {
        try
        {
            await _context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
    public async Task TrySeedAsync()
    {
        // Default roles
        var adminRole = new IdentityRole(nameof(Role.Admin));

        if (_roleManager.Roles.All(r => r.Name != adminRole.Name))
        {
            await _roleManager.CreateAsync(adminRole);
        }

        var userRole = new IdentityRole(nameof(Role.User));

        if (_roleManager.Roles.All(r => r.Name != userRole.Name))
        {
            await _roleManager.CreateAsync(userRole);
        }

        // Default users
        var admin = new AppUser
        {
            Id = "19a59129-6c20-417a-834d-11a208d32d96",
            Email = "admin@localhost",
            UserName = "admin@localhost",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != admin.Email))
        {
            await _userManager.CreateAsync(admin, admin.Email);

            if (!string.IsNullOrWhiteSpace(adminRole.Name))
            {
                await _userManager.AddToRolesAsync(admin, [adminRole.Name]);
            }
        }

        var user = new AppUser
        {
            Id = "b6327240-0aea-46fc-863a-777fc4e42560",
            Email = "user@localhost",
            UserName = "user@localhost",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.Email != user.Email))
        {
            await _userManager.CreateAsync(user, user.Email);

            if (!string.IsNullOrWhiteSpace(userRole.Name))
            {
                await _userManager.AddToRolesAsync(user, [userRole.Name]);
            }
        }

        // CATEGORIES
        if (!_context.Categories.Any())
        {
            _context.Categories.AddRange(
            [
                new(){Id = Guid.NewGuid(),Name = "Tractors", Type = CategoryType.Main},
                new(){Id = Guid.NewGuid(),Name = "Loaders", Type = CategoryType.Main},
                new(){Id = Guid.NewGuid(),Name = "Plows", Type = CategoryType.Attachment},
                new(){Id = Guid.NewGuid(),Name = "Compines", Type = CategoryType.Main}
            ]);
            _context.SaveChanges();
        }

        // MODELS
        if (!_context.Models.Any())
        {
            var tractorsId = _context.Categories.First(c => c.Name == "Tractors").Id;
            var loadersId = _context.Categories.First(c => c.Name == "Loaders").Id;
            var plowsId = _context.Categories.First(c => c.Name == "Plows").Id;

            _context.Models.AddRange(
            [
                new(){Id = Guid.NewGuid(), CategoryId = tractorsId, Name = "Newholland 210", AddedHours = 250 },
                new(){Id = Guid.NewGuid(), CategoryId = tractorsId, Name = "Case IH 220", AddedHours = 250 },
                new(){Id = Guid.NewGuid(), CategoryId = loadersId, Name = "Caterpillar 966L", AddedHours = 150 },
                new(){Id = Guid.NewGuid(), CategoryId = loadersId, Name = "Newholland", AddedHours = 200 },
                new(){Id = Guid.NewGuid(), CategoryId = plowsId, Name = "7 سلاح", AddedHours = null },
                new(){Id = Guid.NewGuid(), CategoryId = plowsId, Name = "9 سلاح", AddedHours = null }
            ]);
            _context.SaveChanges();
        }
    }
    
}
public static class InitialiserExtensions
    {
        public static async Task InitialiseDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var initialiser = scope.ServiceProvider.GetRequiredService<AppDbContextInitializer>();

            await initialiser.InitialiseAsync();

            await initialiser.SeedAsync();
        }
    }