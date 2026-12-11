// <copyright file="UsageAggregation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The usage of a metered line in a billing period, aggregated and rated (table "sub_usage_aggregations", Laravel
/// "UsageAggregation"). It is billed in arrears by the next invoice of the subscription and never changes once billed.
/// </summary>
public sealed class UsageAggregation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UsageAggregation"/> class.
    /// </summary>
    /// <param name="subscriptionItemId">The metered line.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    public UsageAggregation(Guid subscriptionItemId, DateOnly periodStart, DateOnly periodEnd)
    {
        SubscriptionItemId = subscriptionItemId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
    }

    /// <summary>Initializes a new instance of the <see cref="UsageAggregation"/> class for the persistence layer.</summary>
    private UsageAggregation()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the metered line.</summary>
    public Guid SubscriptionItemId { get; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>Gets the quantity consumed in the period.</summary>
    public decimal TotalConsumed { get; private set; }

    /// <summary>Gets the free allowance of the plan.</summary>
    public decimal IncludedAllowance { get; private set; }

    /// <summary>Gets the quantity above the allowance.</summary>
    public decimal BillableOverage { get; private set; }

    /// <summary>Gets the price of one unit above the allowance.</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Gets the amount to bill.</summary>
    public decimal BillableAmount { get; private set; }

    /// <summary>Gets a value indicating whether an invoice billed it.</summary>
    public bool IsBilled { get; private set; }

    /// <summary>Gets when an invoice billed it.</summary>
    public DateTime? BilledAt { get; private set; }

    /// <summary>Gets the billed period that carried it.</summary>
    public Guid? InvoiceScheduleId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the rating of the period.</summary>
    /// <param name="consumed">The quantity consumed.</param>
    /// <param name="included">The free allowance.</param>
    /// <param name="overage">The quantity above the allowance.</param>
    /// <param name="unitPrice">The price of one unit above the allowance.</param>
    /// <param name="amount">The amount to bill.</param>
    public void Rate(decimal consumed, decimal included, decimal overage, decimal unitPrice, decimal amount)
    {
        TotalConsumed = SubscriptionMoney.Round4(consumed);
        IncludedAllowance = SubscriptionMoney.Round4(included);
        BillableOverage = SubscriptionMoney.Round4(overage);
        UnitPrice = SubscriptionMoney.Round4(unitPrice);
        BillableAmount = SubscriptionMoney.Round2(amount);
        IsBilled = false;
    }

    /// <summary>Marks the aggregation as billed.</summary>
    /// <param name="now">The moment.</param>
    /// <param name="scheduleId">The billed period that carries it.</param>
    public void MarkBilled(DateTime now, Guid scheduleId)
    {
        IsBilled = true;
        BilledAt = now;
        InvoiceScheduleId = scheduleId;
    }
}
