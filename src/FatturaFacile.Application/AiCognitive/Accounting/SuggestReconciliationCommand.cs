// <copyright file="SuggestReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Proposes matches between the unmatched bank transactions and the open invoices (Laravel "AiSuggestionController@reconciliation").
/// </summary>
public sealed record SuggestReconciliationCommand : ICommand<IReadOnlyList<SuggestionDto>>
{
    /// <summary>Gets the most transactions to examine, from 1 to 500; the default is 200.</summary>
    public Optional<int?> Limit { get; init; }

    /// <summary>Gets the flag of the shared job request; it has no effect on the reconciliation.</summary>
    public Optional<bool?> WithAnomalyScan { get; init; }
}
