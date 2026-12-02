namespace AppointmentsApi.Application.Common.Models;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int TotalPages,
    int PageNumber,
    int PageSize)
{
    public static PagedResult<T> Create(int pageNumber, int pageSize, int totalCount, IReadOnlyList<T> items)
    {
        var totalPages = pageSize <= 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<T>(items, totalCount, totalPages, pageNumber, pageSize);
    }
}
