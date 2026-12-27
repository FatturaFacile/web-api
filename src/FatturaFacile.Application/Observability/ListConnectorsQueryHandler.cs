// <copyright file="ListConnectorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ListConnectorsQuery"/>.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="connectors">The connectors.</param>
public sealed class ListConnectorsQueryHandler(ConnectorCatalog catalog, ConnectorStatusService connectors) : IRequestHandler<ListConnectorsQuery, IReadOnlyList<ConnectorDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConnectorDto>> Handle(ListConnectorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ConnectorDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var result = new List<ConnectorDto>();
        foreach (var connector in catalog.All)
        {
            result.Add(await connectors.ViewAsync(connector, forAdministrator: true, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }
}
