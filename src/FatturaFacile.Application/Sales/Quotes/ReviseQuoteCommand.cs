// <copyright file="ReviseQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Creates the next revision of an open quote ("POST /api/v1/sales/quotes/{id}/revise"): a new draft with its own
/// number, the next revision number and the lines given (or those of the revised quote); the revised quote becomes
/// superseded.
/// </summary>
/// <param name="Id">The quote to revise.</param>
public sealed record ReviseQuoteCommand(Guid Id) : ICommand<QuoteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the document date of the revision; a missing date is today on the calendar of the company.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the last day the revision is valid; a missing value keeps the validity of the revised quote.
    /// </summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>
    /// Gets the notes; a missing value keeps those of the revised quote.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the custom text; a missing value keeps that of the revised quote.
    /// </summary>
    public Optional<string?> CustomText { get; init; }

    /// <summary>
    /// Gets the reason of the revision.
    /// </summary>
    public Optional<string?> RevisionNotes { get; init; }

    /// <summary>
    /// Gets the lines of the revision; missing lines copy those of the revised quote.
    /// </summary>
    public Optional<IReadOnlyList<QuoteLineInput>?> Items { get; init; }
}
