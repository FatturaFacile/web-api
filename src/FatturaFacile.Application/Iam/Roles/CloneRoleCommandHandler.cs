// <copyright file="CloneRoleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="CloneRoleCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="store">The parts of the roles.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloneRoleCommandHandler(RoleAccess access, RoleWriter writer, RoleStore store, RolePresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<CloneRoleCommand, RoleDto>
{
    /// <inheritdoc/>
    public Task<RoleDto> Handle(CloneRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoleDto> HandleCoreAsync(CloneRoleCommand request, CancellationToken cancellationToken)
    {
        var held = await access.RequireAsync(PermissionCatalog.RolesCreate, cancellationToken).ConfigureAwait(false);
        var source = await writer.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var original = await presenter.PresentAsync(source, RoleParts.All, cancellationToken).ConfigureAwait(false);
        var permissions = original.Permissions ?? [];
        RoleWriter.EnsureGrantable(permissions, held);
        var copy = await writer.AddAsync(request.Name, source.Description, permissions, cancellationToken).ConfigureAwait(false);
        await store.ReplaceRulesAsync(copy, original.AbacRules ?? [], cancellationToken).ConfigureAwait(false);
        await store.ReplacePoliciesAsync(copy, original.FieldPolicies ?? [], cancellationToken).ConfigureAwait(false);
        await writer.AuditAsync(SecurityAuditEvents.RoleCreated, copy.Key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(copy, RoleParts.All, cancellationToken).ConfigureAwait(false);
    }
}
