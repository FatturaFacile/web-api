// <copyright file="AcknowledgeSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Accounting codings, anomaly flags and predictive recommendations create no record by themselves: approving them records the human
/// decision (and feeds the feedback loop), the follow-up action is a deliberate click in the owning module.
/// </summary>
public sealed class AcknowledgeSuggestionExecutor : ISuggestionExecutor
{
    /// <inheritdoc/>
    public bool Supports(string kind) =>
        !SuggestionKinds.IsDraftEntity(kind) && !string.Equals(kind, SuggestionKinds.ReconciliationMatch, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken) =>
        Task.FromResult(SuggestionOutcome.Acknowledged);
}
