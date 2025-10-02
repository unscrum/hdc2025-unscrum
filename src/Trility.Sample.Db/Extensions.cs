using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Trility.Sample.Db;

public static class Extensions
{
    public static async Task<T> ById<T>(this IQueryable<T> entities, Guid id) where T: GuidId
    {
        return await entities.FirstOrDefaultAsync(p => p.Id == id);
    }
}