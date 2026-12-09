// <copyright file="SupportTicketSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// The helpdesk module that owns the support tickets is not part of this API yet, so a support ticket suggestion cannot be turned
/// into a record: the approval is refused with a readable reason and the item stays in the queue (see the "Known gaps" of the README).
/// </summary>
public sealed class SupportTicketSuggestionExecutor : ISuggestionExecutor
{
    /// <inheritdoc/>
    public bool Supports(string kind) => string.Equals(kind, SuggestionKinds.SupportTicket, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken) =>
        Task.FromException<SuggestionOutcome>(AiCognitiveErrors.TicketsNotSupported());
}
