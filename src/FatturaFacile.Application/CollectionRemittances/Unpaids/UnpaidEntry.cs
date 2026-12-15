// <copyright file="UnpaidEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>An unpaid typed by hand.</summary>
public sealed record UnpaidEntry
{
    /// <summary>Gets the receivable.</summary>
    public Guid? ItemId { get; init; }

    /// <summary>Gets the reference of the receivable, when the receivable is not given.</summary>
    public string? EndToEndId { get; init; }

    /// <summary>Gets the reason code in its code list.</summary>
    public string? ReasonCode { get; init; }

    /// <summary>Gets the code list: ISO (default), CBI or LSV.</summary>
    public string? ReasonSource { get; init; }

    /// <summary>Gets the day of the return.</summary>
    public DateOnly? ReturnDate { get; init; }

    /// <summary>Gets the bank charges.</summary>
    public decimal? BankCharges { get; init; }

    /// <summary>Gets the expenses to charge again.</summary>
    public decimal? PenaltyRebill { get; init; }

    /// <summary>Gets the SEPA R-transaction.</summary>
    public string? RTransaction { get; init; }
}
