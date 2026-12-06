// <copyright file="ReceivableProvisionPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The adjustment of the bad debt provision booked at a date (table "receivable_provision_postings"): the adjustment is the
/// difference between the provision that is due and the sum of the adjustments already booked in the currency.
/// </summary>
/// <param name="asOf">The date of the calculation.</param>
/// <param name="currency">The currency.</param>
/// <param name="totalProvision">The provision that was due.</param>
/// <param name="previousProvision">The provision booked before.</param>
public sealed class ReceivableProvisionPosting(DateOnly asOf, string currency, decimal totalProvision, decimal previousProvision) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the date of the calculation.
    /// </summary>
    public DateOnly AsOf { get; } = asOf;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; } = currency;

    /// <summary>
    /// Gets the provision that was due.
    /// </summary>
    public decimal TotalProvision { get; } = totalProvision;

    /// <summary>
    /// Gets the provision booked before.
    /// </summary>
    public decimal PreviousProvision { get; } = previousProvision;

    /// <summary>
    /// Gets the booked adjustment; negative when the provision is released.
    /// </summary>
    public decimal AdjustmentAmount { get; } = Math.Round(totalProvision - previousProvision, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets the journal entry of the general ledger (slice B3), or <see langword="null"/> while nothing posts there.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the breakdown by aging bucket, as JSON.
    /// </summary>
    public string? Breakdown { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the breakdown by bucket.
    /// </summary>
    /// <param name="breakdown">The JSON text.</param>
    public void SetBreakdown(string? breakdown) => Breakdown = breakdown;

    /// <summary>
    /// Links the journal entry of the ledger.
    /// </summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;
}
