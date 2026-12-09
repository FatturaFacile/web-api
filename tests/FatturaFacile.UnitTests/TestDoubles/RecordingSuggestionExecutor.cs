// <copyright file="RecordingSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Suggestions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An executor of the suggestions of some kinds that records what it was asked to execute, or refuses.
/// </summary>
/// <param name="kinds">The kinds it handles.</param>
public sealed class RecordingSuggestionExecutor(params string[] kinds) : ISuggestionExecutor
{
    public IList<JsonObject> Payloads { get; } = [];

    public Exception? Failure { get; set; }

    public SuggestionOutcome Outcome { get; set; } = new("things", Guid.CreateVersion7());

    public bool Supports(string kind) => kinds.Contains(kind, StringComparer.Ordinal);

    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken)
    {
        Payloads.Add(payload);
        return Failure is null ? Task.FromResult(Outcome) : Task.FromException<SuggestionOutcome>(Failure);
    }
}
