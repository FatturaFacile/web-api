// <copyright file="BillingScheduleItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// An item of a <see cref="BillingSchedule"/> (table "billing_schedule_items"): a milestone billed with a share of the net total
/// of the order, on or after its target date.
/// </summary>
/// <param name="billingScheduleId">The owning plan.</param>
/// <param name="milestoneName">The name of the milestone.</param>
/// <param name="amount">The net amount to invoice (greater than zero).</param>
/// <param name="targetDate">The date from which the item can be invoiced.</param>
public sealed class BillingScheduleItem(Guid billingScheduleId, string milestoneName, decimal amount, DateOnly targetDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the milestone name.
    /// </summary>
    public const int NameMaxLength = 150;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning plan.
    /// </summary>
    public Guid BillingScheduleId { get; } = billingScheduleId;

    /// <summary>
    /// Gets the name of the milestone.
    /// </summary>
    public string MilestoneName { get; } = CatalogText.Required(milestoneName, NameMaxLength, nameof(milestoneName));

    /// <summary>
    /// Gets the project milestone the item refers to, when any.
    /// </summary>
    public Guid? MilestoneId { get; private set; }

    /// <summary>
    /// Gets the share of the net total of the order, when the item was stated as a percentage.
    /// </summary>
    public decimal? Percentage { get; private set; }

    /// <summary>
    /// Gets the net amount to invoice.
    /// </summary>
    public decimal Amount { get; } = amount > 0m
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must be greater than zero.");

    /// <summary>
    /// Gets the date from which the item can be invoiced.
    /// </summary>
    public DateOnly TargetDate { get; } = targetDate;

    /// <summary>
    /// Gets the invoice issued for the item.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the status (see <see cref="BillingPlanStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = BillingPlanStatuses.ItemPending;

    /// <summary>
    /// Gets the time the item was invoiced.
    /// </summary>
    public DateTime? InvoicedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item still waits to be invoiced.
    /// </summary>
    public bool IsPending => string.Equals(Status, BillingPlanStatuses.ItemPending, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the item to a milestone and states the percentage it was computed from.
    /// </summary>
    /// <param name="milestoneId">The project milestone, or <see langword="null"/>.</param>
    /// <param name="percentage">The percentage of the net total of the order, or <see langword="null"/> for an amount.</param>
    public void SetOrigin(Guid? milestoneId, decimal? percentage)
    {
        MilestoneId = milestoneId;
        Percentage = percentage;
    }

    /// <summary>
    /// Records the invoice issued for the item.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="at">The time of the invoice.</param>
    public void MarkInvoiced(Guid invoiceId, DateTime at)
    {
        Status = BillingPlanStatuses.ItemInvoiced;
        InvoiceId = invoiceId;
        InvoicedAt = at;
    }

    /// <summary>
    /// Cancels a pending item (its plan was cancelled).
    /// </summary>
    public void Cancel()
    {
        if (IsPending)
        {
            Status = BillingPlanStatuses.ItemCancelled;
        }
    }
}
