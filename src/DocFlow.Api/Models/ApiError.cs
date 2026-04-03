namespace DocFlow.Api.Models;

public class ApiError
{
    public required string Code { get; set; }
    public required string Message { get; set; }
    public string? Details { get; set; }
}
