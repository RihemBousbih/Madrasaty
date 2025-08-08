using AutoMapper;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;

namespace MadrasatyBackend.Application.Common.Mappings;

internal static class ListMapping
{
    internal static PaginatedList<U> Map<T, U>(this PaginatedList<T> list, IMapper mapper, GetItems<U> request, int count)
    {
        var result = mapper.Map<PaginatedList<U>>(list);

        return new PaginatedList<U>(result.Items, count, request.PageNumber, request.PageSize);
    }
}