// <copyright file="SetConnectorMaintenanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="SetConnectorMaintenanceCommand"/>.</summary>
/// <param name="catalog">The catalog.</param>
/// <param name="connectors">The connectors.</param>
public sealed class SetConnectorMaintenanceCommandHandler(ConnectorCatalog catalog, ConnectorStatusService connectors) : IRequestHandler<SetConnectorMaintenanceCommand, ConnectorDto>
{
    /// <inheritdoc/>
    public Task<ConnectorDto> Handle(SetConnectorMaintenanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConnectorDto> HandleCoreAsync(SetConnectorMaintenanceCommand request, CancellationToken cancellationToken)
    {
        var connector = catalog.Find(request.Key) ?? throw EntityNotFoundException.For("Connector", request.Key);
        var message = string.IsNullOrWhiteSpace(request.Message) ? null : request.Message.Trim();
        await connectors.SetMaintenanceAsync(connector.Key, request.Maintenance == true, message, cancellationToken).ConfigureAwait(false);
        return await connectors.ViewAsync(connector, forAdministrator: true, cancellationToken).ConfigureAwait(false);
    }
}
