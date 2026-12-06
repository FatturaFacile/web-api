// <copyright file="ListScimGroupMappingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ListScimGroupMappingsQuery"/>, ordered by group name.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ListScimGroupMappingsQueryHandler(
    IRepository<ScimGroupMapping> mappings,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider) : IRequestHandler<ListScimGroupMappingsQuery, IReadOnlyList<ScimGroupMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ScimGroupMappingDto>> Handle(ListScimGroupMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ScimGroupMappingDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var rows = await mappings.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var members = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .OrderBy(m => m.GroupName, StringComparer.OrdinalIgnoreCase)
                .Select(m => ScimGroupMappingDto.From(m, members.Count(x => string.Equals(x.Role, m.Role, StringComparison.Ordinal)))),
        ];
    }
}
