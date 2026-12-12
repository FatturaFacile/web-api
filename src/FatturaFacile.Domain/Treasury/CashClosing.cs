// <copyright file="CashClosing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The closing of a day of a cash register: the cash that should be in the till, the cash counted and the difference, table
/// "treasury_cash_closings" (Laravel "CashClosing").
/// </summary>
public sealed class CashClosing : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CashClosing"/> class.
    /// </summary>
    /// <param name="cashRegisterId">The cash register.</param>
    /// <param name="closingDate">The closed day.</param>
    /// <param name="openingBalance">The cash at the start of the day.</param>
    /// <param name="totalIn">The receipts of the day.</param>
    /// <param name="totalOut">The payments of the day.</param>
    /// <param name="expectedBalance">The cash the books say is in the till.</param>
    /// <param name="countedBalance">The cash counted in the till.</param>
    /// <param name="notes">The notes, if any.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public CashClosing(Guid cashRegisterId, DateOnly closingDate, decimal openingBalance, decimal totalIn, decimal totalOut, decimal expectedBalance, decimal countedBalance, string? notes)
    {
        CashRegisterId = cashRegisterId;
        ClosingDate = closingDate;
        OpeningBalance = openingBalance;
        TotalIn = totalIn;
        TotalOut = totalOut;
        ExpectedBalance = expectedBalance;
        CountedBalance = countedBalance;
        Difference = countedBalance - expectedBalance;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CashClosing"/> class for the persistence layer.
    /// </summary>
    private CashClosing()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the cash register.
    /// </summary>
    public Guid CashRegisterId { get; }

    /// <summary>
    /// Gets the closed day.
    /// </summary>
    public DateOnly ClosingDate { get; }

    /// <summary>
    /// Gets the cash at the start of the day.
    /// </summary>
    public decimal OpeningBalance { get; }

    /// <summary>
    /// Gets the receipts of the day.
    /// </summary>
    public decimal TotalIn { get; }

    /// <summary>
    /// Gets the payments of the day.
    /// </summary>
    public decimal TotalOut { get; }

    /// <summary>
    /// Gets the cash the books say is in the till.
    /// </summary>
    public decimal ExpectedBalance { get; }

    /// <summary>
    /// Gets the cash counted in the till.
    /// </summary>
    public decimal CountedBalance { get; }

    /// <summary>
    /// Gets the counted cash less the expected cash: positive for a surplus, negative for a shortage.
    /// </summary>
    public decimal Difference { get; }

    /// <summary>
    /// Gets the journal entry that booked the difference, or <see langword="null"/> when the till balanced.
    /// </summary>
    public Guid? DifferenceJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the journal entry that booked the difference.
    /// </summary>
    /// <param name="journalEntryId">The journal entry.</param>
    public void LinkDifferenceJournal(Guid journalEntryId) => DifferenceJournalEntryId = journalEntryId;
}
