// <copyright file="DeleteRoleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="DeleteRoleCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="assignments">The role assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRoleCommandHandler(RoleAccess access, RoleWriter writer, IRepository<RoleAssignment> assignments, IUnitOfWork unitOfWork) : IRequestHandler<DeleteRoleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.RolesDelete, cancellationToken).ConfigureAwait(false);
        var role = await writer.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (await assignments.AnyAsync(a => a.RoleId == role.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RoleErrors.RoleInUse();
        }

        writer.Remove(role);
        await writer.AuditAsync(SecurityAuditEvents.RoleDeleted, role.Key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
