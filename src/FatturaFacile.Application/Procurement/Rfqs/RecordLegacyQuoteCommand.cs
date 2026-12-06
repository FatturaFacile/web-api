// <copyright file="RecordLegacyQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Records the quote a supplier sent back, entered by the buyer (Laravel "RfqService::recordQuote").
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record RecordLegacyQuoteCommand(Guid Id) : ICommand<RfqLegacyQuoteDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the supplier that quoted.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the reference of the supplier.
    /// </summary>
    public string? QuoteReference { get; init; }

    /// <summary>
    /// Gets the day of the quote.
    /// </summary>
    public DateOnly? QuoteDate { get; init; }

    /// <summary>
    /// Gets the last day the quote is valid.
    /// </summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the quoted lines.
    /// </summary>
    public IReadOnlyList<RfqLegacyQuoteLineInput> Lines { get; init; } = [];
}
