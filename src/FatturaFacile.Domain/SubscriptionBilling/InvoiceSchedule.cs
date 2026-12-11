// <copyright file="InvoiceSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A billed period of a subscription (table "sub_invoice_schedules", Laravel "InvoiceSchedule"): the service period, the date it is
/// billed, the amounts, the invoice (or credit note) it produced and the error of a failed attempt.
/// </summary>
public sealed class InvoiceSchedule : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest error kept.</summary>
    public const int ErrorMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="InvoiceSchedule"/> class.
    /// </summary>
    /// <param name="subscriptionId">The subscription.</param>
    /// <param name="billingKind">The kind of period, see <see cref="InvoiceScheduleKinds"/>.</param>
    /// <param name="scheduledBillingDate">The date it is billed.</param>
    /// <param name="servicePeriodStart">The first day of the service.</param>
    /// <param name="servicePeriodEnd">The last day of the service.</param>
    /// <param name="status">The first status, see <see cref="InvoiceScheduleStatuses"/>.</param>
    public InvoiceSchedule(Guid subscriptionId, string billingKind, DateOnly scheduledBillingDate, DateOnly servicePeriodStart, DateOnly servicePeriodEnd, string status)
    {
        SubscriptionId = subscriptionId;
        BillingKind = billingKind;
        ScheduledBillingDate = scheduledBillingDate;
        ServicePeriodStart = servicePeriodStart;
        ServicePeriodEnd = servicePeriodEnd;
        Status = status;
    }

    /// <summary>Initializes a new instance of the <see cref="InvoiceSchedule"/> class for the persistence layer.</summary>
    private InvoiceSchedule()
    {
        BillingKind = InvoiceScheduleKinds.Recurring;
        Status = InvoiceScheduleStatuses.Scheduled;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the subscription.</summary>
    public Guid SubscriptionId { get; }

    /// <summary>Gets the kind of period.</summary>
    public string BillingKind { get; }

    /// <summary>Gets the billing run that produced it, when there is one.</summary>
    public Guid? BillingRunId { get; private set; }

    /// <summary>Gets the date it is billed.</summary>
    public DateOnly ScheduledBillingDate { get; }

    /// <summary>Gets the first day of the service.</summary>
    public DateOnly ServicePeriodStart { get; }

    /// <summary>Gets the last day of the service.</summary>
    public DateOnly ServicePeriodEnd { get; }

    /// <summary>Gets the gross amount (negative for a credit).</summary>
    public decimal EstimatedAmount { get; private set; }

    /// <summary>Gets the net amount (negative for a credit).</summary>
    public decimal NetAmount { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the credit note.</summary>
    public Guid? CreditNoteId { get; private set; }

    /// <summary>Gets the error of a failed or skipped period.</summary>
    public string? Error { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Links the period to the billing run that produced it.</summary>
    /// <param name="billingRunId">The billing run.</param>
    public void AssignRun(Guid? billingRunId) => BillingRunId = billingRunId;

    /// <summary>Sets the net amount claimed before the invoice exists.</summary>
    /// <param name="netAmount">The net amount.</param>
    public void Claim(decimal netAmount) => NetAmount = SubscriptionMoney.Round2(netAmount);

    /// <summary>Records the invoice of the period.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="grossAmount">The gross amount of the invoice.</param>
    /// <param name="netAmount">The net amount of the invoice.</param>
    public void MarkInvoiced(Guid invoiceId, decimal grossAmount, decimal netAmount)
    {
        Status = InvoiceScheduleStatuses.Invoiced;
        InvoiceId = invoiceId;
        EstimatedAmount = SubscriptionMoney.Round2(grossAmount);
        NetAmount = SubscriptionMoney.Round2(netAmount);
        Error = null;
    }

    /// <summary>Records the credit note of the period: the invoice credited and the note, with negative amounts.</summary>
    /// <param name="invoiceId">The invoice that is credited.</param>
    /// <param name="creditNoteId">The credit note.</param>
    /// <param name="grossAmount">The gross amount of the credit note.</param>
    /// <param name="netAmount">The net amount of the credit note.</param>
    public void MarkCredited(Guid invoiceId, Guid creditNoteId, decimal grossAmount, decimal netAmount)
    {
        Status = InvoiceScheduleStatuses.Invoiced;
        InvoiceId = invoiceId;
        CreditNoteId = creditNoteId;
        EstimatedAmount = -SubscriptionMoney.Round2(grossAmount);
        NetAmount = -SubscriptionMoney.Round2(netAmount);
    }

    /// <summary>Marks the period as having nothing to invoice.</summary>
    /// <param name="reason">Why.</param>
    public void Skip(string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        Status = InvoiceScheduleStatuses.Skipped;
        Error = Cut(reason);
    }

    /// <summary>Marks the period as failed.</summary>
    /// <param name="error">The error.</param>
    public void Fail(string error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Status = InvoiceScheduleStatuses.Failed;
        Error = Cut(error);
    }

    private static string Cut(string text) => text.Length > ErrorMaxLength ? text[..ErrorMaxLength] : text;
}
