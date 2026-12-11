// <copyright file="RevenueSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A monthly slice of the revenue of a performance obligation (table "sub_revenue_schedules", Laravel "RevenueSchedule"): the amount
/// that moves from the deferred revenue to the revenue at the end of a month.
/// </summary>
public sealed class RevenueSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RevenueSchedule"/> class.
    /// </summary>
    /// <param name="performanceObligationId">The obligation.</param>
    /// <param name="periodDate">The last day of the month of the slice.</param>
    /// <param name="scheduledAmount">The amount of the slice, negative for a credit.</param>
    public RevenueSchedule(Guid performanceObligationId, DateOnly periodDate, decimal scheduledAmount)
    {
        PerformanceObligationId = performanceObligationId;
        PeriodDate = periodDate;
        ScheduledAmount = SubscriptionMoney.Round2(scheduledAmount);
    }

    /// <summary>Initializes a new instance of the <see cref="RevenueSchedule"/> class for the persistence layer.</summary>
    private RevenueSchedule()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the obligation.</summary>
    public Guid PerformanceObligationId { get; }

    /// <summary>Gets the last day of the month of the slice.</summary>
    public DateOnly PeriodDate { get; }

    /// <summary>Gets the amount of the slice.</summary>
    public decimal ScheduledAmount { get; }

    /// <summary>Gets the amount recognized.</summary>
    public decimal RecognizedAmount { get; private set; }

    /// <summary>Gets a value indicating whether the slice is recognized.</summary>
    public bool IsRecognized { get; private set; }

    /// <summary>Gets when the slice was recognized.</summary>
    public DateTime? RecognizedAt { get; private set; }

    /// <summary>Gets the ledger entry that recognized the slice.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Marks the slice as recognized.</summary>
    /// <param name="now">The moment.</param>
    /// <param name="journalEntryId">The ledger entry.</param>
    public void Recognize(DateTime now, Guid? journalEntryId)
    {
        IsRecognized = true;
        RecognizedAt = now;
        RecognizedAmount = ScheduledAmount;
        JournalEntryId = journalEntryId;
    }
}
