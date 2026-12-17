// <copyright file="ListEdgeGatewaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>Lists the gateways by name.</summary>
/// <param name="gateways">The gateways.</param>
public sealed class ListEdgeGatewaysQueryHandler(IRepository<ManufacturingEdgeGateway> gateways)
    : IRequestHandler<ListEdgeGatewaysQuery, IReadOnlyList<EdgeGatewayDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<EdgeGatewayDto>> Handle(ListEdgeGatewaysQuery request, CancellationToken cancellationToken)
    {
        var rows = await gateways.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase).Select(g => new EdgeGatewayDto(g.Id, g.Name, g.IsActive, g.LastSeenAt))];
    }
}
