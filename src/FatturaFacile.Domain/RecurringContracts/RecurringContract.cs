// <copyright file="RecurringContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// A contract that is invoiced again and again (table "recurring_contracts"): maintenance, rental, licence or service
/// subscription. Its lines, its indexation clause and its indexation history are separate rows.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="contractNumber">The number, unique in the company.</param>
/// <param name="title">The title.</param>
/// <param name="contractType">The kind of contract, see <see cref="RecurringContractTypes"/>.</param>
/// <param name="startDate">The first day of the contract.</param>
/// <param name="currency">The currency of the invoices (CHF or EUR).</param>
public sealed class RecurringContract(Guid customerId, string contractNumber, string title, string contractType, DateOnly startDate, string currency)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest contract number.</summary>
    public const int NumberMaxLength = 64;

    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>Longest payment method.</summary>
    public const int PaymentMethodMaxLength = 64;

    /// <summary>The notice period (days) a new contract gets.</summary>
    public const int DefaultNoticePeriodDays = 30;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the customer (a contact).</summary>
    public Guid CustomerId { get; private set; } = customerId;

    /// <summary>Gets the contract number, unique in the company.</summary>
    public string ContractNumber { get; private set; } = CatalogText.Required(contractNumber, NumberMaxLength, nameof(contractNumber));

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; } = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>Gets the kind of contract.</summary>
    public string ContractType { get; private set; } = CatalogText.Required(contractType, 32, nameof(contractType));

    /// <summary>Gets the lifecycle state, see <see cref="RecurringContractStatuses"/>.</summary>
    public string Status { get; private set; } = RecurringContractStatuses.Draft;

    /// <summary>Gets the first day of the contract.</summary>
    public DateOnly StartDate { get; private set; } = startDate;

    /// <summary>Gets the last day of the contract; null for an evergreen contract.</summary>
    public DateOnly? EndDate { get; private set; }

    /// <summary>Gets the billing cycle, see <see cref="BillingFrequencies"/>.</summary>
    public string BillingFrequency { get; private set; } = BillingFrequencies.Monthly;

    /// <summary>Gets the length of the cycle in days, for the "custom_days" cycle.</summary>
    public int? CustomIntervalDays { get; private set; }

    /// <summary>Gets when a cycle is invoiced, see <see cref="BillingTimings"/>.</summary>
    public string BillingTiming { get; private set; } = BillingTimings.InAdvance;

    /// <summary>Gets the day the next invoice is due.</summary>
    public DateOnly NextBillingDate { get; private set; } = startDate;

    /// <summary>Gets the day of the last invoice.</summary>
    public DateOnly? LastBilledDate { get; private set; }

    /// <summary>Gets a value indicating whether the contract renews itself at its end.</summary>
    public bool AutoRenew { get; private set; }

    /// <summary>Gets the months a renewal adds.</summary>
    public int? RenewalPeriodMonths { get; private set; }

    /// <summary>Gets the days of notice before the end.</summary>
    public int NoticePeriodDays { get; private set; } = DefaultNoticePeriodDays;

    /// <summary>Gets the currency of the invoices.</summary>
    public string Currency { get; private set; } = CatalogText.Required(currency, 3, nameof(currency));

    /// <summary>Gets the payment term of the invoices.</summary>
    public Guid? PaymentTermId { get; private set; }

    /// <summary>Gets the payment method printed on the invoices.</summary>
    public string? PaymentMethod { get; private set; }

    /// <summary>Gets a value indicating whether the generated invoices are issued (otherwise they stay drafts).</summary>
    public bool InvoiceAutoIssue { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets why the contract was cancelled.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Gets when the contract was cancelled.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Changes the customer.</summary>
    /// <param name="newCustomerId">The customer.</param>
    public void AssignCustomer(Guid newCustomerId) => CustomerId = newCustomerId;

    /// <summary>Sets the number, the title, the kind and the notes.</summary>
    /// <param name="number">The contract number.</param>
    /// <param name="newTitle">The title.</param>
    /// <param name="type">The kind of contract.</param>
    /// <param name="newNotes">The notes, or null.</param>
    public void Describe(string number, string newTitle, string type, string? newNotes)
    {
        ContractNumber = CatalogText.Required(number, NumberMaxLength, nameof(number));
        Title = CatalogText.Required(newTitle, TitleMaxLength, nameof(newTitle));
        ContractType = CatalogText.Required(type, 32, nameof(type));
        Notes = newNotes;
    }

    /// <summary>Sets the lifecycle state.</summary>
    /// <param name="status">The state, see <see cref="RecurringContractStatuses"/>.</param>
    public void SetStatus(string status) => Status = CatalogText.Required(status, 32, nameof(status));

    /// <summary>Sets the term of the contract.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day, or null.</param>
    public void SetTerm(DateOnly start, DateOnly? end)
    {
        StartDate = start;
        EndDate = end;
    }

    /// <summary>Sets how the contract is invoiced.</summary>
    /// <param name="frequency">The cycle.</param>
    /// <param name="customDays">The cycle length in days, or null.</param>
    /// <param name="timing">Advance or arrears.</param>
    /// <param name="nextBilling">The next due day.</param>
    public void SetBilling(string frequency, int? customDays, string timing, DateOnly nextBilling)
    {
        BillingFrequency = CatalogText.Required(frequency, 32, nameof(frequency));
        CustomIntervalDays = customDays;
        BillingTiming = CatalogText.Required(timing, 32, nameof(timing));
        NextBillingDate = nextBilling;
    }

    /// <summary>Sets the renewal terms.</summary>
    /// <param name="autoRenew">Whether the contract renews itself.</param>
    /// <param name="months">The months a renewal adds, or null.</param>
    /// <param name="noticeDays">The days of notice.</param>
    public void SetRenewal(bool autoRenew, int? months, int noticeDays)
    {
        AutoRenew = autoRenew;
        RenewalPeriodMonths = months;
        NoticePeriodDays = noticeDays;
    }

    /// <summary>Cancels the contract and keeps why and when.</summary>
    /// <param name="reason">The reason, or null.</param>
    /// <param name="at">When the contract was cancelled.</param>
    public void Cancel(string? reason, DateTime at)
    {
        Status = RecurringContractStatuses.Cancelled;
        CancellationReason = reason;
        CancelledAt = at;
    }

    /// <summary>Extends the contract by a renewal: the end moves and the contract is active again.</summary>
    /// <param name="newEnd">The new last day.</param>
    public void Renew(DateOnly newEnd)
    {
        EndDate = newEnd;
        Status = RecurringContractStatuses.Active;
    }

    /// <summary>Records that a cycle was invoiced and moves the next invoice day.</summary>
    /// <param name="lastBilled">The last day of the cycle that was invoiced.</param>
    /// <param name="nextBilling">The next day an invoice is due.</param>
    public void RecordBilling(DateOnly lastBilled, DateOnly nextBilling)
    {
        LastBilledDate = lastBilled;
        NextBillingDate = nextBilling;
    }

    /// <summary>Sets the currency of the invoices.</summary>
    /// <param name="newCurrency">The currency (CHF or EUR).</param>
    public void SetCurrency(string newCurrency) => Currency = CatalogText.Required(newCurrency, 3, nameof(newCurrency));

    /// <summary>Sets how the invoices are paid.</summary>
    /// <param name="termId">The payment term, or null.</param>
    /// <param name="method">The payment method, or null.</param>
    /// <param name="autoIssue">Whether the invoices are issued without review.</param>
    public void SetPayment(Guid? termId, string? method, bool autoIssue)
    {
        PaymentTermId = termId;
        PaymentMethod = CatalogText.Optional(method, PaymentMethodMaxLength, nameof(method));
        InvoiceAutoIssue = autoIssue;
    }
}
