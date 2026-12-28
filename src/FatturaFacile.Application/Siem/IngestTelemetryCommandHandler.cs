// <copyright file="IngestTelemetryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="IngestTelemetryCommand"/>.</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class IngestTelemetryCommandHandler(ISiemLedger ledger, IDateTimeProvider clock, IOptions<SiemOptions> options) : IRequestHandler<IngestTelemetryCommand, int>
{
    private static readonly string[] ClientComponents = [ServiceComponents.AngularWeb, ServiceComponents.WpfClient, ServiceComponents.FlutterMobile];

    /// <inheritdoc/>
    public Task<int> Handle(IngestTelemetryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(IngestTelemetryCommand request, CancellationToken cancellationToken)
    {
        var records = (request.Errors ?? [])
            .Where(e => !request.ClientsOnly || ClientComponents.Contains(e.ServiceComponent, StringComparer.Ordinal))
            .Select(e => TechnicalErrorFactory.Create(e, request.TenantId, clock.UtcNow))
            .ToList();
        if (options.Value.Enabled && records.Count > 0)
        {
            await ledger.AddErrorsAsync(records, cancellationToken).ConfigureAwait(false);
        }

        return records.Count;
    }
}
