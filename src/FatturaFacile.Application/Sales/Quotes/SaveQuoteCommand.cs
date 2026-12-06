// <copyright file="SaveQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Creates a quote ("POST /api/v1/sales/quotes", full validation) or updates the supplied fields of one ("PUT|PATCH
/// /api/v1/sales/quotes/{id}", partial validation). Supplied lines replace the stored ones and the totals are
/// recomputed.
/// </summary>
/// <param name="Id">The quote to update, or <see langword="null"/> to create one.</param>
public sealed record SaveQuoteCommand(Guid? Id = null) : ICommand<QuoteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<IReadOnlyList<QuoteLineInput>?> Items { get; init; }

    /// <summary>
    /// Gets the last day the quote is valid.
    /// </summary>
    public Optional<DateOnly?> ValidUntil { get; init; }

    /// <summary>
    /// Gets the status given by hand (see "QuoteStatus.Manual").
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets the custom text.
    /// </summary>
    public Optional<string?> CustomText { get; init; }

    /// <summary>
    /// Gets the revision notes.
    /// </summary>
    public Optional<string?> RevisionNotes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the customer may choose among the optional lines.
    /// </summary>
    public Optional<bool?> AllowOptionalSelection { get; init; }
}
