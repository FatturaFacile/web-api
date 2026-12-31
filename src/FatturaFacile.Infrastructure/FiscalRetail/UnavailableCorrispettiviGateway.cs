// <copyright file="UnavailableCorrispettiviGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.FiscalRetail;

/// <summary>
/// A channel that is configured but not implemented, such as the Agenzia delle Entrate: there is no agreement and no record
/// layout yet, so every call is refused instead of pretending.
/// </summary>
/// <param name="name">The configured driver.</param>
public sealed class UnavailableCorrispettiviGateway(string name) : ICorrispettiviGateway
{
    /// <inheritdoc/>
    public string Name => name;

    /// <inheritdoc/>
    public void EnsureAvailable() => throw Refusal();

    /// <inheritdoc/>
    public Task<CorrispettiviSubmission> SendDocumentAsync(CommercialDocument document, Guid idempotencyKey, CancellationToken cancellationToken) =>
        Task.FromException<CorrispettiviSubmission>(Refusal());

    /// <inheritdoc/>
    public Task<CorrispettiviSubmission> SendDayAsync(DateOnly businessDate, IReadOnlyList<DailyCorrispettivo> rows, Guid idempotencyKey, CancellationToken cancellationToken) =>
        Task.FromException<CorrispettiviSubmission>(Refusal());

    private static BusinessRuleViolationException Refusal() =>
        new("corrispettivi_gateway_unavailable", "The transmission channel of the corrispettivi is not available.");
}
