// <copyright file="CreateCustomsSpotQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Quotes a dossier with free lines.</summary>
public sealed record CreateCustomsSpotQuoteCommand : ICommand<CustomsQuoteDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the last day the quote holds.</summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<CustomsQuoteLineInput>?> Lines { get; init; }
}
