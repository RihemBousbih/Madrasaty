using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Application.Common.Mappings;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;

namespace MadrasatyBackend.Application.Common.Extensions;

internal static class DbPage
{
    internal static async Task<PaginatedList<U>> GetPage<T, U>(this IQueryable<U> results, GetItems<T> request)
    {
        if (string.IsNullOrWhiteSpace(request.OrderBy))
        {
            // Unordered list
            return request.IsPaged
                 ? await results.PaginatedListAsync(request.PageNumber, request.PageSize)
                 : await results.OffsetListAsync(request.Offset, request.Take);
        }

        if (request.IsOrderAsc)
        {
            // Ordered list (ASC)
            return request.IsPaged
                    ? await results
                        .OrderBy(x => EF.Property<object>(x!, request.OrderBy))
                        .PaginatedListAsync(request.PageNumber, request.PageSize)

                    : await results
                        .OrderBy(x => EF.Property<object>(x!, request.OrderBy))
                        .OffsetListAsync(request.Offset, request.Take);
        }

        // Ordered list (DESC)
        return await results
                .OrderByDescending(x => EF.Property<object>(x!, request.OrderBy))
                .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}