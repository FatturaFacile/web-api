// <copyright file="IPredictiveSignals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// The statistical signals the predictive insights are built on: the cash flow projection and the payment behaviour models of the
/// forecasting module, and the reorder rules of the stock. Those modules are not migrated yet, so the infrastructure registers a default
/// that has no signals; the numbers always come from the models, never from a language model.
/// </summary>
public interface IPredictiveSignals
{
    /// <summary>Gets the cash flow projection with confidence bands.</summary>
    /// <param name="horizonDays">The days to project; <see langword="null"/> for the default of the forecast.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The projection, or <see langword="null"/> when no forecast was run.</returns>
    public Task<CashFlowProjection?> CashFlowAsync(int? horizonDays, CancellationToken cancellationToken);

    /// <summary>Gets the payment behaviour models of the customers, the riskiest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The models.</returns>
    public Task<IReadOnlyList<PaymentBehaviour>> PaymentBehavioursAsync(CancellationToken cancellationToken);

    /// <summary>Gets the stock items at or below their reorder point.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    public Task<IReadOnlyList<ReorderCandidate>> ReorderCandidatesAsync(CancellationToken cancellationToken);
}
