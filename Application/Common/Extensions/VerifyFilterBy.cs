using MadrasatyBackend.Application.Common.Queries;

namespace MadrasatyBackend.Application.Common.Extensions;

public static class VerifyFilter
{
    public static void VerifyFilterBy<T>(this GetItems<T> query, string defaultColumnName)
    {
        if (string.IsNullOrWhiteSpace(query.FilterBy))
        {
            query.FilterBy = defaultColumnName;  // Id
        }
    }
}