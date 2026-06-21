using Application.Interfaces.Repository;
using Domain.Entities;
using Infrastructure.Persistense;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Seed;

public static class Seeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        
        var adminEmail = "admin@gmail.com";
        var existingAdmin = await userRepository.GetByEmailAsync(adminEmail);

        if (existingAdmin == null)
        {
            var admin = new User
            {
                FullName = "Admin",
                Email = adminEmail,
                PasswordHash = "Admin@123!",
                Role = "Admin",
                PhoneNumber = "+992023523838",
                IsActive = true
            };

            await userRepository.AddAsync(admin);
        }

        await context.SaveChangesAsync();
    }
}