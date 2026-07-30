using CustomWorkFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomWorkFlow.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new Context(
            serviceProvider.GetRequiredService<DbContextOptions<Context>>());

        // Ensure DB is created (or use Migrate() if using migrations)
        context.Database.Migrate();

        // Check if data already exists
        if (context.RequestTypes.Any())
        {
            return; // DB has already been seeded
        }

        context.RequestTypes.AddRange(
            new RequestType { Name = "Approval", Stages = new ()
            {
                new Stage{Name = "ISSO", Description="Is SO", SingleEditor = true, CanDeny = true, CanCancel = false},
                new Stage{Name = "ISSM", Description="ISSM", SingleEditor = false, CanDeny = true, CanCancel = true},
            }},
            new RequestType { Name = "Receive", Stages = new ()
            {
                new Stage{Name = "Coordinator", Description="Coordinates", SingleEditor = true, CanDeny = false, CanCancel = false},
                new Stage{Name = "ISSO", Description="Is SO", SingleEditor = true, CanDeny = true, CanCancel = false},
            }}
        );

        context.SaveChanges();
    }
}