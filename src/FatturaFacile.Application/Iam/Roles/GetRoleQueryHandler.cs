// <copyright file="GetRoleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="GetRoleQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="writer">The role writer.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetRoleQueryHandler(RoleAccess access, RoleWriter writer, RolePresenter presenter) : IRequestHandler<GetRoleQuery, RoleDto>
{
    /// <inheritdoc/>
    public Task<RoleDto> Handle(GetRoleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoleDto> HandleCoreAsync(GetRoleQuery request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.RolesView, cancellationToken).ConfigureAwait(false);
        var role = await writer.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(role, request.Parts, cancellationToken).ConfigureAwait(false);
    }
}
