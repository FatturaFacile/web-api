// <copyright file="CreateRoleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="CreateRoleCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRoleCommandHandler(RoleAccess access, RoleWriter writer, RolePresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<CreateRoleCommand, RoleDto>
{
    /// <inheritdoc/>
    public Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoleDto> HandleCoreAsync(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var held = await access.RequireAsync(PermissionCatalog.RolesCreate, cancellationToken).ConfigureAwait(false);
        var permissions = request.Input.Permissions!;
        RoleWriter.EnsureGrantable(permissions, held);
        var role = await writer.AddAsync(request.Input.Name!, request.Input.Description, permissions, cancellationToken).ConfigureAwait(false);
        await writer.AuditAsync(SecurityAuditEvents.RoleCreated, role.Key, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(role, RoleParts.Permissions, cancellationToken).ConfigureAwait(false);
    }
}
