using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MadrasatyBackend.Application.Common.Extensions;

internal static class DbFind
{
    public static IEnumerable<T> FindPredicate<T>(this DbSet<T> dbSet, Expression<Func<T, bool>> predicate) where T : class
    {
        var local = dbSet.Local.Where(predicate.Compile());
        return local.Any()
            ? local
            : dbSet.Where(predicate).ToArray();
    }

    public static async Task<IEnumerable<T>> FindPredicateAsync<T>(this DbSet<T> dbSet, Expression<Func<T, bool>> predicate) where T : class
    {
        var local = dbSet.Local.Where(predicate.Compile());
        return local.Any()
                    ? local
                    : await dbSet.Where(predicate).ToArrayAsync().ConfigureAwait(false);
    }
}