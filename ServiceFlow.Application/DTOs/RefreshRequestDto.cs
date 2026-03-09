namespace ServiceFlow.Application.DTOs;

public class RefreshRequestDto
{
    // The expired or near-expiry Access Token (JWT)
    public string AccessToken { get; set; } = string.Empty;

    // The long-lived Refresh Token stored in the database
    public string RefreshToken { get; set; } = string.Empty;
}