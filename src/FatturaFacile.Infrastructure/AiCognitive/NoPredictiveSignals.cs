// <copyright file="NoPredictiveSignals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Insights;

namespace FatturaFacile.Infrastructure.AiCognitive;

/// <summary>
/// The default <see cref="IPredictiveSignals"/>: the forecasting and stock modules are not migrated yet, so there is no projection, no
/// payment behaviour model and no reorder rule. The churn check and the anomaly guard, which read the invoices, still run.
/// </summary>
public sealed class NoPredictiveSignals : IPredictiveSignals
{
    /// <inheritdoc/>
    public Task<CashFlowProjection?> CashFlowAsync(int? horizonDays, CancellationToken cancellationToken) =>
        Task.FromResult<CashFlowProjection?>(result: null);

    /// <inheritdoc/>
    public Task<IReadOnlyList<PaymentBehaviour>> PaymentBehavioursAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PaymentBehaviour>>([]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ReorderCandidate>> ReorderCandidatesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ReorderCandidate>>([]);
}
