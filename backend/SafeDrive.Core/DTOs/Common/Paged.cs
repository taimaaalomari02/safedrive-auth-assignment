namespace SafeDrive.Core.DTOs.Common
{
    public record PagedResponseDto<T>(IEnumerable<T> Items, int PageNumber, int PageSize, int TotalCount, int TotalPages);

}
