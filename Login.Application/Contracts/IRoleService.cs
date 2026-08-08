namespace Login.Application.Contracts;

public interface IRoleService
{
    Task<IReadOnlyList<RoleDto>> GetActiveRolesAsync(CancellationToken cancellationToken = default);
}