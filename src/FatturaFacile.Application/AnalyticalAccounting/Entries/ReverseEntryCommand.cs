// <copyright file="ReverseEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Reverses an analytical entry with a compensating entry: the original stays in the book flagged as reversed.</summary>
public sealed record ReverseEntryCommand : ICommand<EntryDto>, ITransactionalRequest
{
    /// <summary>Gets the entry to reverse.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason, used as the description of the reversal (up to 255 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
