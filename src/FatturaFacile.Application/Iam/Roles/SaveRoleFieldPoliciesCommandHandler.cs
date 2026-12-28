// <copyright file="SaveRoleFieldPoliciesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="SaveRoleFieldPoliciesCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRoleFieldPoliciesCommandHandler(RoleAccess access, RoleWriter writer, RoleStore store, IUnitOfWork unitOfWork) : IRequestHandler<SaveRoleFieldPoliciesCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(SaveRoleFieldPoliciesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(SaveRoleFieldPoliciesCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.RolesUpdate, cancellationToken).ConfigureAwait(false);
        var role = await writer.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var policies = request.Input.Policies!.Select(p => new RoleFieldPolicyDto(p.Resource!, p.Field!, p.Visibility!, p.Kind ?? FieldVisibilities.AmountKind));
        await store.ReplacePoliciesAsync(role, policies, cancellationToken).ConfigureAwait(false);
        writer.Touch(role);
        await writer.AuditAsync(SecurityAuditEvents.RoleFieldPoliciesUpdated, role.Key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
