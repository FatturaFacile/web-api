// <copyright file="RejectSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Rejects a suggestion with a feedback reason, which is kept for the feedback loop and the audit trail.
/// </summary>
/// <param name="Id">The suggestion.</param>
public sealed record RejectSuggestionCommand(Guid Id) : ICommand<SuggestionDto>, ITransactionalRequest
{
    /// <summary>Gets the reason, from 3 to 1000 characters (required).</summary>
    public Optional<string?> Reason { get; init; }
}
