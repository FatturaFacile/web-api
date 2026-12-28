// <copyright file="UpdateRoleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="UpdateRoleCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRoleCommandHandler(RoleAccess access, RoleWriter writer, RoleStore store, RolePresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<UpdateRoleCommand, RoleDto?>
{
    /// <inheritdoc/>
    public Task<RoleDto?> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoleDto?> HandleCoreAsync(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var held = await access.RequireAsync(PermissionCatalog.RolesUpdate, cancellationToken).ConfigureAwait(false);
        var role = await writer.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrEmpty(request.ExpectedVersion) && !string.Equals(request.ExpectedVersion, RoleVersion.Of(role.UpdatedAt), StringComparison.Ordinal))
        {
            return null;
        }

        var input = request.Input;
        role.Describe(input.Name ?? role.Name, input.Description ?? role.Description);
        if (input.Permissions is { } permissions)
        {
            var current = (await store.PermissionsAsync([role.Id], cancellationToken).ConfigureAwait(false)).Select(p => p.Permission).ToHashSet(StringComparer.Ordinal);
            RoleWriter.EnsureGrantable(permissions.Where(p => !current.Contains(p)), held);
            await store.ReplacePermissionsAsync(role, permissions, cancellationToken).ConfigureAwait(false);
        }

        writer.Touch(role);
        await writer.AuditAsync(SecurityAuditEvents.RoleUpdated, role.Key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(role, RoleParts.Permissions, cancellationToken).ConfigureAwait(false);
    }
}
