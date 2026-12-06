// <copyright file="BillingSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A billing plan (table "billing_schedules"): the milestone billing of a sales order. Each item is a share of the net total of
/// the order, invoiced on its own on or after its target date. An order billed by a plan is not billed by quantities.
/// </summary>
/// <param name="customerId">The customer contact.</param>
/// <param name="salesOrderId">The billed order.</param>
/// <param name="scheduleNumber">The number taken from the billing plan series.</param>
/// <param name="currency">The ISO 4217 currency code of the order.</param>
public sealed class BillingSchedule(Guid customerId, Guid salesOrderId, string scheduleNumber, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the schedule number.
    /// </summary>
    public const int NumberMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the billed order.
    /// </summary>
    public Guid SalesOrderId { get; } = salesOrderId;

    /// <summary>
    /// Gets the customer agreement the plan belongs to (owned by the agreements module, not ported yet).
    /// </summary>
    public Guid? CustomerAgreementId { get; }

    /// <summary>
    /// Gets the number taken from the billing plan series.
    /// </summary>
    public string ScheduleNumber { get; } = CatalogText.Required(scheduleNumber, NumberMaxLength, nameof(scheduleNumber));

    /// <summary>
    /// Gets the type of the plan.
    /// </summary>
    public string ScheduleType { get; } = BillingPlanStatuses.MilestoneType;

    /// <summary>
    /// Gets the frequency of a recurring plan (not used by milestone plans).
    /// </summary>
    public string? Frequency { get; }

    /// <summary>
    /// Gets the total of the plan.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the amount invoiced so far.
    /// </summary>
    public decimal BilledAmount { get; private set; }

    /// <summary>
    /// Gets the amount still to invoice.
    /// </summary>
    public decimal RemainingAmount { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the status (see <see cref="BillingPlanStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = BillingPlanStatuses.Active;

    /// <summary>
    /// Gets the first target date.
    /// </summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>
    /// Gets the last target date.
    /// </summary>
    public DateOnly? EndDate { get; private set; }

    /// <summary>
    /// Gets the target date of the next item to invoice.
    /// </summary>
    public DateOnly? NextBillingDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the total and the dates of a new plan.
    /// </summary>
    /// <param name="total">The total of the items (greater than zero).</param>
    /// <param name="startDate">The earliest target date.</param>
    /// <param name="endDate">The latest target date.</param>
    /// <exception cref="ArgumentOutOfRangeException">The total is not positive.</exception>
    public void Plan(decimal total, DateOnly startDate, DateOnly endDate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);
        TotalAmount = total;
        BilledAmount = 0m;
        RemainingAmount = total;
        StartDate = startDate;
        EndDate = endDate;
        NextBillingDate = startDate;
    }

    /// <summary>
    /// Refreshes the plan after an item was invoiced: the billed and remaining amounts, the status and the next date.
    /// </summary>
    /// <param name="billed">The amount of the invoiced items.</param>
    /// <param name="nextTargetDate">The target date of the earliest pending item, or <see langword="null"/> when none is left.</param>
    public void RecordBilling(decimal billed, DateOnly? nextTargetDate)
    {
        BilledAmount = billed;
        RemainingAmount = TotalAmount - billed;
        Status = nextTargetDate is null ? BillingPlanStatuses.Completed : BillingPlanStatuses.Active;
        NextBillingDate = nextTargetDate;
    }

    /// <summary>
    /// Cancels the plan.
    /// </summary>
    public void Cancel()
    {
        Status = BillingPlanStatuses.Cancelled;
        NextBillingDate = null;
    }

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim().ToUpperInvariant();
        return trimmed.Length == 3
            ? trimmed
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be a three-letter ISO 4217 code.");
    }
}
