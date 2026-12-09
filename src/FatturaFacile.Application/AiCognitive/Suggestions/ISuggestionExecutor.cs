// <copyright file="ISuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Carries out an approved suggestion (Laravel "SuggestionExecutorInterface"): creates the ERP record of a draft, links a bank
/// transaction, or only acknowledges an alert. The payload is the final one (edited by the reviewer, or the proposal as it was).
/// </summary>
public interface ISuggestionExecutor
{
    /// <summary>Determines whether the executor handles a kind of suggestion.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>True when it handles the kind.</returns>
    public bool Supports(string kind);

    /// <summary>Executes the suggestion.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="payload">The final payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was created.</returns>
    /// <exception cref="BusinessRuleViolationException">The payload cannot be turned into a record; the reviewer can edit it and retry.</exception>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken);
}
