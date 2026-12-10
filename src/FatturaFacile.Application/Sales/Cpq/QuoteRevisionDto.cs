// <copyright file="QuoteRevisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// One revision of a quote in the revision history.
/// </summary>
/// <param name="Id">The identifier of the revision.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="RevisionNumber">The revision number (1, 2, ...).</param>
/// <param name="Status">The status.</param>
/// <param name="IsCurrentRevision">Whether it is the current revision.</param>
/// <param name="RevisionNotes">What changed in the revision.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalGross">The grand total.</param>
/// <param name="CreatedAt">The instant the revision was created.</param>
public sealed record QuoteRevisionDto(
    Guid Id,
    string QuoteNumber,
    int RevisionNumber,
    string Status,
    bool IsCurrentRevision,
    string? RevisionNotes,
    decimal TotalNet,
    decimal TotalGross,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Builds the history entry of a revision.
    /// </summary>
    /// <param name="quote">The revision.</param>
    /// <returns>The entry.</returns>
    public static QuoteRevisionDto From(Quote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new QuoteRevisionDto(
            quote.Id,
            quote.QuoteNumber,
            quote.RevisionNumber,
            quote.Status,
            quote.IsCurrentRevision,
            quote.RevisionNotes,
            quote.TotalNet,
            quote.TotalGross,
            quote.CreatedAt);
    }
}
