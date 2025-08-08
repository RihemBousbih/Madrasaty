using System.Linq.Expressions;

namespace MadrasatyBackend.Application.Common.Extensions;

internal static class DbFilter
{
    public static Expression<Func<T, bool>> Filter<T>(string filterColumn, string filterText)
    {
        var param          = Expression.Parameter(typeof(T), "type");  // filterColumn);
        var propExpression = Expression.Property(param, filterColumn);

        var method         = typeof(string).GetMethod("Contains", new[] { typeof(string) });
        var value          = Expression.Constant(filterText, typeof(string));

        return Expression.Lambda<Func<T, bool>>(
            Expression.Call(propExpression, method!, value),
            param
        );
    }

    public static Expression<Func<T, bool>> FilterExact<T>(string filterColumn, string filterText)
    {
        var param          = Expression.Parameter(typeof(T), "type");  // filterColumn);
        var propExpression = Expression.Property(param, filterColumn);

        return Expression.Lambda<Func<T, bool>>(
            Expression.Equal(
                propExpression,
                Expression.Constant(filterText)
            ),
            param
        );
    }
}