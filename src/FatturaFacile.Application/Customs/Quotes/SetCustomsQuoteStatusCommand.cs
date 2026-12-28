// <copyright file="SetCustomsQuoteStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Marks a quote as sent, accepted or rejected.</summary>
public sealed record SetCustomsQuoteStatusCommand : ICommand<CustomsQuoteDto>, ITransactionalRequest
{
    /// <summary>Gets the quote.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new status.</summary>
    public Optional<string?> Status { get; init; }
}
