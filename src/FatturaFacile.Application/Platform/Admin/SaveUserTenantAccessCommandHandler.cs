// <copyright file="SaveUserTenantAccessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="SaveUserTenantAccessCommand"/>: creates or updates the membership of the user in the company.
/// An owner cannot be demoted when it is the last active owner (409).
/// </summary>
/// <param name="directory">The platform directory.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="modules">The module permission catalogue.</param>
/// <param name="reader">The access reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="segregation">The segregation of duties rules.</param>
public sealed class SaveUserTenantAccessCommandHandler(
    IPlatformAdminDirectory directory,
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    IRepository<ModulePermission> modules,
    UserTenantAccessReader reader,
    IUnitOfWork unitOfWork,
    GovernanceSod segregation) : IRequestHandler<SaveUserTenantAccessCommand, IReadOnlyList<UserTenantAccessDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UserTenantAccessDto>> Handle(SaveUserTenantAccessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<UserTenantAccessDto>> HandleCoreAsync(SaveUserTenantAccessCommand command, CancellationToken cancellationToken)
    {
        _ = await directory.FindUserAsync(command.UserId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.UserNotFound, "The user does not exist.", parameters: null);
        _ = await tenants.GetByIdAsync(command.TenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.TenantNotFound, "The company does not exist.", parameters: null);
        var levels = await ReadLevelsAsync(command, cancellationToken).ConfigureAwait(false);

        var members = await memberships.ListAsync(m => m.TenantId == command.TenantId, cancellationToken).ConfigureAwait(false);
        var membership = members.FirstOrDefault(m => m.UserId == command.UserId);
        var role = command.Role.HasValue ? command.Role.Value!.Trim() : membership?.Role ?? TenantRoles.Member;
        var permissions = MemberAccessLevels.Apply(membership?.Permissions ?? [], levels);

        await segregation.ReviewAssignmentAsync(command.TenantId, command.UserId, role, [.. permissions], cancellationToken).ConfigureAwait(false);
        if (membership is null)
        {
            var created = new TenantMembership(command.TenantId, command.UserId, role);
            created.ReplacePermissions(permissions);
            await memberships.AddAsync(created, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            if (membership.IsOwner && !string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal))
            {
                OwnerGuard.EnsureAnotherOwner(members, command.UserId);
            }

            membership.ChangeRole(role);
            membership.ReplacePermissions(permissions);
            memberships.Update(membership);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.TenantsOfAsync(command.UserId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyDictionary<string, string?>> ReadLevelsAsync(SaveUserTenantAccessCommand command, CancellationToken cancellationToken)
    {
        if (!command.Modules.HasValue || command.Modules.Value is not { Count: > 0 } requested)
        {
            return new Dictionary<string, string?>(StringComparer.Ordinal);
        }

        var known = (await modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Select(m => m.Module)
            .ToHashSet(StringComparer.Ordinal);
        Dictionary<string, IReadOnlyList<string>> errors = [with(StringComparer.Ordinal)];
        foreach (var (module, level) in requested)
        {
            if (!known.Contains(module))
            {
                errors["modules." + module] = [$"The module {module} does not exist."];
            }
            else if (level is null || !AdminAccessCatalog.Levels.Contains(level, StringComparer.Ordinal))
            {
                errors["modules." + module] = ["The selected modules level is invalid."];
            }
        }

        return errors.Count > 0 ? throw new RequestValidationException(errors) : requested;
    }
}
