namespace Flashcore.DTOs;

public record AuthResponseDto(
    string Token,
    string Email,
    DateTime Expiration
);