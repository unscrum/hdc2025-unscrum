using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Trility.Sample.Db;

    public static class Bootstrap
    {
        public static IServiceCollection AddSampleDbContext(this IServiceCollection sc, IConfiguration configuration, string connectionStringName = "SampleDb")
        {
            return sc.AddDbContext<SampleDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString(connectionStringName), o=>o.UseNetTopologySuite())
            );
        }
        
        public static IServiceCollection AddSampleDbContextPool(this IServiceCollection sc, IConfiguration configuration, string connectionStringName = "SampleDb")
        {
            return sc.AddDbContextPool<SampleDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString(connectionStringName), o=>o.UseNetTopologySuite())
            );
        }
    }
