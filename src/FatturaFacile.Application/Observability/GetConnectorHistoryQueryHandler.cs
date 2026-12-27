// <copyright file="GetConnectorHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetConnectorHistoryQuery"/>.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="connectors">The connectors.</param>
public sealed class GetConnectorHistoryQueryHandler(ConnectorCatalog catalog, ConnectorStatusService connectors) : IRequestHandler<GetConnectorHistoryQuery, ConnectorHistoryDto>
{
    /// <inheritdoc/>
    public Task<ConnectorHistoryDto> Handle(GetConnectorHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConnectorHistoryDto> HandleCoreAsync(GetConnectorHistoryQuery request, CancellationToken cancellationToken)
    {
        var connector = catalog.Find(request.Key) ?? throw EntityNotFoundException.For("Connector", request.Key);
        var view = await connectors.ViewAsync(connector, forAdministrator: true, cancellationToken).ConfigureAwait(false);
        var checks = await connectors.ChecksAsync(connector.Key, request.Window.HoursOr(24), cancellationToken).ConfigureAwait(false);
        return new ConnectorHistoryDto(view, checks);
    }
}
