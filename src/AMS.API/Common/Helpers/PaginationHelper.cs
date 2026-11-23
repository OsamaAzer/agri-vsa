namespace AMS.API.Common.Helpers;

public static class PaginationHelper
{
    public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize, CancellationToken ct)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;

        pageSize = pageSize < 1 || pageSize > 100 ? 10 : pageSize;

        var totalCount = await query.CountAsync(ct);

        var data = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PaginatedList<T>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            Items = data
        };
    }
}
public class PaginatedList<T>
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }

    public IReadOnlyCollection<T>? Items { get; init; }
}