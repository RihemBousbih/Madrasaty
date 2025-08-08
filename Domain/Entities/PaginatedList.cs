using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace QuranRecitation.Data.Model
{
    public class PaginatedList<T>
    {
        public List<T> Items { get; }
        public int PageNumber { get; }
        public int TotalPages { get; }
        public int TotalCount { get; }
        public string ParentName { get; } = string.Empty;

        public PaginatedList()
        {
            Items = new List<T>();
        }

        public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            TotalCount = count;
            Items = items;
        }

        public PaginatedList(List<T> items, int count, string parentName = "")
        {
            TotalCount = count > 0 ? count : items.Count;
            TotalPages = (int)Math.Ceiling(count / (double)items.Count);
            Items = items;
            ParentName = parentName;
        }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public static PaginatedList<T> Create(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize)
                              .ToList();

            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }

        public static PaginatedList<T> GetOffset(IEnumerable<T> source, int offset, int take)
        {
            var count = source.Count();
            var items = source.Skip(offset)
                              .Take(take)
                              .ToList();

            return new PaginatedList<T>(items, count);
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageNumber - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            return new PaginatedList<T>(items, count, pageNumber, pageSize);
        }

        public static async Task<PaginatedList<T>> GetOffsetAsync(IQueryable<T> source, int offset, int take)
        {
            var count = await source.CountAsync();
            var items = await source.Skip(offset)
                                    .Take(take)
                                    .ToListAsync();

            return new PaginatedList<T>(items, count);
        }
    }
}