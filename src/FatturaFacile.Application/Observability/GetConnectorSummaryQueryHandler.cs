// <copyright file="GetConnectorSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetConnectorSummaryQuery"/>.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="connectors">The connectors.</param>
public sealed class GetConnectorSummaryQueryHandler(ConnectorCatalog catalog, ConnectorStatusService connectors) : IRequestHandler<GetConnectorSummaryQuery, ConnectorSummaryDto>
{
    /// <inheritdoc/>
    public Task<ConnectorSummaryDto> Handle(GetConnectorSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ConnectorSummaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var views = new List<ConnectorDto>();
        foreach (var connector in catalog.All)
        {
            views.Add(await connectors.ViewAsync(connector, forAdministrator: false, cancellationToken).ConfigureAwait(false));
        }

        return new ConnectorSummaryDto(ConnectorStates.Worst(views.Select(v => v.Status)), views.Max(v => v.LastCheckedAt), views);
    }
}
