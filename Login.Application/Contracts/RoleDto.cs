namespace Login.Application.Contracts;

public record RoleDto(
    int Id,
    string Name,
    string? Description
)
{ }