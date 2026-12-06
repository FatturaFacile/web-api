// <copyright file="PayablePaymentRunOffset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A credit note offset against an invoice inside a payment run (table "ap_payment_run_offsets").
/// </summary>
/// <param name="paymentRunId">The payment run.</param>
/// <param name="debitItemId">The invoice.</param>
/// <param name="creditItemId">The credit note.</param>
/// <param name="amount">The amount offset.</param>
public sealed class PayablePaymentRunOffset(Guid paymentRunId, Guid debitItemId, Guid creditItemId, decimal amount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the payment run.
    /// </summary>
    public Guid PaymentRunId { get; } = paymentRunId;

    /// <summary>
    /// Gets the invoice.
    /// </summary>
    public Guid DebitItemId { get; } = debitItemId;

    /// <summary>
    /// Gets the credit note.
    /// </summary>
    public Guid CreditItemId { get; } = creditItemId;

    /// <summary>
    /// Gets the amount offset.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
