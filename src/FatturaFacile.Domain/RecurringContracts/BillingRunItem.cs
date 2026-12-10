// <copyright file="BillingRunItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// What a billing run did with one contract (table "recurring_billing_run_items"): the invoice it generated, or why it did not.
/// The idempotency key of a successful item is unique in the company, so a cycle is invoiced once.
/// </summary>
/// <param name="runId">The run.</param>
/// <param name="recurringContractId">The contract.</param>
/// <param name="billingPeriodStart">The first day of the invoiced cycle.</param>
/// <param name="billingPeriodEnd">The last day of the invoiced cycle.</param>
/// <param name="idempotencyKey">The key of the contract and cycle.</param>
/// <param name="status">The outcome, see <see cref="BillingRunItemStatuses"/>.</param>
public sealed class BillingRunItem(Guid runId, Guid recurringContractId, DateOnly billingPeriodStart, DateOnly billingPeriodEnd, string idempotencyKey, string status)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest idempotency key.</summary>
    public const int KeyMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the run.</summary>
    public Guid RunId { get; } = runId;

    /// <summary>Gets the contract.</summary>
    public Guid RecurringContractId { get; } = recurringContractId;

    /// <summary>Gets the first day of the invoiced cycle.</summary>
    public DateOnly BillingPeriodStart { get; } = billingPeriodStart;

    /// <summary>Gets the last day of the invoiced cycle.</summary>
    public DateOnly BillingPeriodEnd { get; } = billingPeriodEnd;

    /// <summary>Gets the key of the contract and cycle.</summary>
    public string IdempotencyKey { get; } = idempotencyKey;

    /// <summary>Gets the invoice the item generated (or the one an earlier run generated, for a skipped item).</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the outcome.</summary>
    public string Status { get; } = status;

    /// <summary>Gets why the item was skipped or failed.</summary>
    public string? ErrorMessage { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Links the invoice of the item.</summary>
    /// <param name="invoiceId">The invoice, or null.</param>
    public void LinkInvoice(Guid? invoiceId) => InvoiceId = invoiceId;

    /// <summary>Keeps why the item was skipped or failed.</summary>
    /// <param name="message">The message.</param>
    public void Explain(string? message) => ErrorMessage = message;
}
