// <copyright file="InvoiceCreditApplication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The application of (part of) a credit note to an invoice of the same customer (table "invoice_credit_applications"): the
/// applied amount counts as collected on the target invoice.
/// </summary>
/// <param name="creditNoteId">The credit note that is applied.</param>
/// <param name="targetInvoiceId">The invoice the credit is applied to (column "original_invoice_id").</param>
/// <param name="appliedAmount">The applied amount (greater than zero).</param>
/// <param name="applicationDate">The day the credit was applied.</param>
public sealed class InvoiceCreditApplication(Guid creditNoteId, Guid targetInvoiceId, decimal appliedAmount, DateOnly applicationDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the credit note that is applied.
    /// </summary>
    public Guid CreditNoteId { get; } = creditNoteId;

    /// <summary>
    /// Gets the invoice the credit is applied to.
    /// </summary>
    public Guid TargetInvoiceId { get; } = targetInvoiceId;

    /// <summary>
    /// Gets the applied amount.
    /// </summary>
    public decimal AppliedAmount { get; } = appliedAmount > 0
        ? appliedAmount
        : throw new ArgumentOutOfRangeException(nameof(appliedAmount), appliedAmount, "The applied amount must be greater than zero.");

    /// <summary>
    /// Gets the day the credit was applied.
    /// </summary>
    public DateOnly ApplicationDate { get; } = applicationDate;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the user who applied the credit.
    /// </summary>
    public Guid? AppliedBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who applied the credit and the notes.
    /// </summary>
    /// <param name="appliedBy">The user, or <see langword="null"/>.</param>
    /// <param name="notes">The notes.</param>
    public void Record(Guid? appliedBy, string? notes)
    {
        AppliedBy = appliedBy;
        Notes = notes;
    }
}
