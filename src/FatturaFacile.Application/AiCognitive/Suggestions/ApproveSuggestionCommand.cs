// <copyright file="ApproveSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Approves a suggestion as proposed, or with the corrected payload (Edit and Approve). The ERP record is created through the same
/// commands the rest of the API uses; an incomplete proposal is refused with a readable reason and stays in the queue.
/// </summary>
/// <param name="Id">The suggestion.</param>
public sealed record ApproveSuggestionCommand(Guid Id) : ICommand<SuggestionDto>, ITransactionalRequest
{
    /// <summary>Gets the payload as the reviewer corrected it; absent or null approves as proposed.</summary>
    public Optional<JsonElement?> EditedPayload { get; init; }

    /// <summary>Gets the comment of the reviewer.</summary>
    public Optional<string?> Feedback { get; init; }
}
