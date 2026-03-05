using BugTrackingSystem.API.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace BugTrackingSystem.Tests.Factory
{
    public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add InMemory database
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });

                // Create the service provider
                var sp = services.BuildServiceProvider();

                // Create a scope to obtain a reference to the database context
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<ApplicationDbContext>();

                    // Ensure the database is created
                    db.Database.EnsureCreated();

                    // Seed test data if needed
                    SeedTestData(db);
                }
            });
        }

        private void SeedTestData(ApplicationDbContext context)
        {
            // Seed test users
            if (!context.Users.Any())
            {
                var testUser = new BugTrackingSystem.API.Models.User
                {
                    Name = "Test User",
                    Email = "test@example.com",
                    Role = "User",
                    PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi", // password
                    CreatedAt = DateTime.UtcNow
                };

                var testAdmin = new BugTrackingSystem.API.Models.User
                {
                    Name = "Test Admin",
                    Email = "admin@example.com",
                    Role = "Admin",
                    PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi", // password
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.AddRange(testUser, testAdmin);
                context.SaveChanges();

                // Seed test issues
                if (!context.Issues.Any())
                {
                    var testIssue = new BugTrackingSystem.API.Models.Issue
                    {
                        Title = "Test Issue",
                        Description = "This is a test issue",
                        Status = "Open",
                        Priority = "Medium",
                        CreatedById = testUser.Id,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Issues.Add(testIssue);
                    context.SaveChanges();
                }
            }
        }
    }
}
