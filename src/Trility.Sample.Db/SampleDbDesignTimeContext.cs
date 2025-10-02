using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Trility.Sample.Db;

public class SampleDbDesignTimeContext : IDesignTimeDbContextFactory<SampleDbContext>
{
    public SampleDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<SampleDbContext>();
        builder.UseSqlServer(
            "Server=tcp:your-sql-dev-hdc-2025.database.windows.net,1433;Initial Catalog=db-hdc-2025;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;Persist Security Info=False;Authentication=Active Directory Default;",
            o => o.UseNetTopologySuite());
                
        return new SampleDbContext(builder.Options);
    }
}
