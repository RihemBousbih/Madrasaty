using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Queries;

namespace MadrasatyBackend.Application.Common.Extensions;

internal static class DbList
{
//    internal static IQueryable<U> GetList<T, U>(this IApplicationDbContext context)
//        where U : class
//    {
//        return string.IsNullOrWhiteSpace(request.Filter) || string.IsNullOrWhiteSpace(request.FilterBy)
//            ? context.Set<U>().AsNoTracking()
//            : context.Set<U>().AsNoTracking()
//                     .Where(DbFilter.Filter<U>(request.FilterBy, request.Filter));
//    }

//    internal static IQueryable<U> GetList<T, U>(this IApplicationDbContext context, GetItems<T> request)
//        where U : class
//    {
//        return string.IsNullOrWhiteSpace(request.Filter) || string.IsNullOrWhiteSpace(request.FilterBy)
//            ? context.Set<U>().AsNoTracking()
//            : context.Set<U>().AsNoTracking()
//                     .Where(DbFilter.Filter<U>(request.FilterBy, request.Filter));
//    }

//    internal static U? GetItem<T, U>(this IApplicationDbContext context, GetItem<T> request, Expression<Func<U, bool>> condition)
//        where U : class
//    {
//        return context.Set<U>()
//                      .AsNoTracking()
//                      .FirstOrDefault(condition);
//    }
}