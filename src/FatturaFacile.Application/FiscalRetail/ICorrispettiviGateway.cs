// <copyright file="ICorrispettiviGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// A transmission channel of commercial documents and daily totals. Calls are made after the data is committed and may be
/// repeated after a failure with the same idempotency key.
/// </summary>
public interface ICorrispettiviGateway
{
    /// <summary>Gets the identifier stored on documents and daily rows.</summary>
    public string Name { get; }

    /// <summary>Refuses at once when the channel cannot transmit at all, so nothing is numbered or closed for it.</summary>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The channel is not available.</exception>
    public void EnsureAvailable();

    /// <summary>Sends a commercial document.</summary>
    /// <param name="document">The document.</param>
    /// <param name="idempotencyKey">The key of the transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<CorrispettiviSubmission> SendDocumentAsync(CommercialDocument document, Guid idempotencyKey, CancellationToken cancellationToken);

    /// <summary>Sends the closed totals of a day.</summary>
    /// <param name="businessDate">The day.</param>
    /// <param name="rows">One row per VAT rate or nature.</param>
    /// <param name="idempotencyKey">The key of the transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<CorrispettiviSubmission> SendDayAsync(DateOnly businessDate, IReadOnlyList<DailyCorrispettivo> rows, Guid idempotencyKey, CancellationToken cancellationToken);
}
