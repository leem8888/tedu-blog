using Microsoft.EntityFrameworkCore;
using TeduBlog.Data;

namespace TeduBlog.Api;

public static class MigrationManager
{

    public static WebApplication MigrateDatabase(this WebApplication app)
    {
        try
        {
            using (var scope = app.Services.CreateScope())
            {
                using (var context = scope.ServiceProvider.GetRequiredService<TeduBlogDbContext>())
                {
                    context.Database.Migrate();
                    new DataSeeder().SeedAsync(context).Wait();
                }
            }
            return app;
        }
        catch (Exception exx)
        {

            throw;
        }
       
    }
}
