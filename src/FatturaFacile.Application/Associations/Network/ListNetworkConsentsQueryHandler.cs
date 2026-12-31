// <copyright file="ListNetworkConsentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Handles <see cref="ListNetworkConsentsQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="links">The affiliations.</param>
/// <param name="tenants">The companies.</param>
/// <param name="grid">The grid.</param>
public sealed class ListNetworkConsentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationNetworkLink> links,
    IRepository<Tenant> tenants,
    IGridQuery grid)
    : IRequestHandler<ListNetworkConsentsQuery, GridResult<NetworkLinkDto>>
{
    private static readonly GridColumnMap<AssociationNetworkLink> Columns = new GridColumnMap<AssociationNetworkLink>()
        .Add("requested_at", x => x.RequestedAt)
        .Add("status", x => x.Status);

    /// <inheritdoc/>
    public Task<GridResult<NetworkLinkDto>> Handle(ListNetworkConsentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<NetworkLinkDto>> HandleCoreAsync(ListNetworkConsentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireNetworkAsync(cancellationToken).ConfigureAwait(false);
        var result = await grid.ExecuteAsync(
            links.Query().OrderByDescending(l => l.RequestedAt).ThenByDescending(l => l.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        var parentIds = (await links.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).Select(l => l.ParentTenantId).Distinct().ToList();
        var rows = await tenants.ListAsync(t => parentIds.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        var parents = rows.ToDictionary(t => t.Id, t => new NetworkParentDto(t.Id, t.Name));
        return result.Map(l => NetworkLinkDto.From(l, parents.GetValueOrDefault(l.ParentTenantId)));
    }
}
