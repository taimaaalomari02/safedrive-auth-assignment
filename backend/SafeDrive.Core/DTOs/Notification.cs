namespace SafeDrive.Core.DTOs
{
    public record NotificationResponseDto(
     int Id,
     string Title,
     string Message,
     string? Link,
     bool IsRead,
     DateTime CreatedAt
     );
}
