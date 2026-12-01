using System.Net;

namespace Application.Responces;

public class PagedResponse<T> : ApiResponse<List<T>>
{
    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages => (int)(((long)TotalCount + PageSize - 1) / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PagedResponse(
        IReadOnlyList<T> data,
        int totalCount,
        int pageNumber,
        int pageSize,
        string message = "Success")
        : base(HttpStatusCode.OK, message, data.ToList())
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }
}
