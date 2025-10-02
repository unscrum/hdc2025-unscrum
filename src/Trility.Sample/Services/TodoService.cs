using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Trility.Sample.Db;

namespace Trility.Sample.Services;

public interface ITodoService
{
    Task<Todo[]> GetTodos(bool all);
}
internal class TodoService(SampleDbContext db): ITodoService
{
    public Task<Todo[]> GetTodos(bool all)
    {
        var todos = db.Todos.AsNoTracking();
        if (!all)
        {
            todos = todos.Where(p => !p.Completed.HasValue);
        }
        return db.Todos.OrderBy(p=>p.Title).ToArrayAsync();
    }
}