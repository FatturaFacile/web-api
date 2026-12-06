// <copyright file="InvoiceInstallment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// An installment ("scadenza") of the payment schedule of an issued invoice (table "invoice_installments"). The schedule is
/// fixed at issue from the payment term of the document; what is paid and open on each installment is derived from the
/// payments of the invoice.
/// </summary>
/// <param name="invoiceId">The invoice.</param>
/// <param name="sequence">The position inside the schedule (one-based).</param>
/// <param name="dueDate">The due date.</param>
/// <param name="amount">The amount due on that date (greater than zero).</param>
public sealed class InvoiceInstallment(Guid invoiceId, int sequence, DateOnly dueDate, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the invoice.
    /// </summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>
    /// Gets the position inside the schedule (one-based).
    /// </summary>
    public int Sequence { get; } = sequence;

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public DateOnly DueDate { get; } = dueDate;

    /// <summary>
    /// Gets the amount due on that date.
    /// </summary>
    public decimal Amount { get; } = amount > 0m
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must be greater than zero.");

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
