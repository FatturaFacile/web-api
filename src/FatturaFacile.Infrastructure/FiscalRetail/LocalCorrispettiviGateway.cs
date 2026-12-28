// <copyright file="LocalCorrispettiviGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.FiscalRetail;

/// <summary>Records without transmitting: nothing leaves the application, so the status is "simulated".</summary>
public sealed class LocalCorrispettiviGateway : ICorrispettiviGateway
{
    /// <inheritdoc/>
    public string Name => "local";

    /// <inheritdoc/>
    public void EnsureAvailable()
    {
        // The local channel always records.
    }

    /// <inheritdoc/>
    public Task<CorrispettiviSubmission> SendDocumentAsync(CommercialDocument document, Guid idempotencyKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Task.FromResult(new CorrispettiviSubmission(CorrispettiviGatewayStatuses.Simulated, "LOCAL-" + document.Id));
    }

    /// <inheritdoc/>
    public Task<CorrispettiviSubmission> SendDayAsync(DateOnly businessDate, IReadOnlyList<DailyCorrispettivo> rows, Guid idempotencyKey, CancellationToken cancellationToken) =>
        Task.FromResult(new CorrispettiviSubmission(CorrispettiviGatewayStatuses.Simulated, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"LOCAL-{businessDate:yyyy-MM-dd}")));
}
