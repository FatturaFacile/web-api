// <copyright file="ListZonesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Handles <see cref="ListZonesQuery"/>.
/// </summary>
/// <param name="catalogue">The zones.</param>
public sealed class ListZonesQueryHandler(ZoneCatalogue catalogue) : IRequestHandler<ListZonesQuery, IReadOnlyList<ZoneDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ZoneDto>> Handle(ListZonesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ZoneDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await catalogue.AllAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ZoneDto.From)];
    }
}
