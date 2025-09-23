using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TeduBlog.Data;

public class TeduBlogContextFactory : IDesignTimeDbContextFactory<TeduBlogDbContext>
{
    //Hướng dẫn đến file cấu hình appsettings.json
    public TeduBlogDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory()) // Ensure System.IO is referenced for Directory
             .AddJsonFile("appsettings.json")
             .Build();
        var builder = new DbContextOptionsBuilder<TeduBlogDbContext>();
        builder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        return new TeduBlogDbContext(builder.Options);
    }
}
