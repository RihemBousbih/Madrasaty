using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Application.Common.Models;

namespace MadrasatyBackend.Application.Common.Mappings;

public static class MappingExtensions
{
    public static PaginatedList<TDestination> PaginatedListAsync<TDestination>(this IEnumerable<TDestination> list, int pageNumber, int pageSize)
        => PaginatedList<TDestination>.Create(list, pageNumber, pageSize);

    public static PaginatedList<TDestination> OffsetListAsync<TDestination>(this IEnumerable<TDestination> list, int offset, int take)
        => PaginatedList<TDestination>.GetOffset(list, offset, take);

    // ====

    public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize)
        => PaginatedList<TDestination>.CreateAsync(queryable, pageNumber, pageSize);

    public static Task<PaginatedList<TDestination>> OffsetListAsync<TDestination>(this IQueryable<TDestination> queryable, int offset, int take)
        => PaginatedList<TDestination>.GetOffsetAsync(queryable, offset, take);

    public static Task<List<TDestination>> ProjectToListAsync<TDestination>(this IQueryable queryable, IConfigurationProvider configuration)
        => queryable.ProjectTo<TDestination>(configuration).ToListAsync();
}