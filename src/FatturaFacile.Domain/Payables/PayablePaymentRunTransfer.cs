// <copyright file="PayablePaymentRunTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A bank transfer of a payment run (table "ap_payment_run_transfers"): one per supplier, creditor IBAN and currency.
/// </summary>
/// <param name="paymentRunId">The payment run.</param>
/// <param name="supplierId">The supplier.</param>
/// <param name="currency">The currency.</param>
public sealed class PayablePaymentRunTransfer(Guid paymentRunId, Guid supplierId, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a transfer still to be made.</summary>
    public const string StatusPending = "pending";

    /// <summary>The status of a transfer that was made.</summary>
    public const string StatusPaid = "paid";

    /// <summary>The status of a transfer fully covered by credit notes (nothing to transfer).</summary>
    public const string StatusNetted = "netted";

    /// <summary>The maximum length of the transfer reference.</summary>
    public const int ReferenceMaxLength = 140;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the payment run.
    /// </summary>
    public Guid PaymentRunId { get; } = paymentRunId;

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the creditor IBAN.
    /// </summary>
    public string? CreditorIban { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; } = currency;

    /// <summary>
    /// Gets the sum of the open amounts of the invoices.
    /// </summary>
    public decimal GrossAmount { get; private set; }

    /// <summary>
    /// Gets the cash discount taken.
    /// </summary>
    public decimal SkontoAmount { get; private set; }

    /// <summary>
    /// Gets the credit notes offset.
    /// </summary>
    public decimal CreditNettedAmount { get; private set; }

    /// <summary>
    /// Gets the cash to transfer.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Gets the number of invoices the transfer pays.
    /// </summary>
    public int ItemsCount { get; private set; }

    /// <summary>
    /// Gets the payment reference.
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the status of the transfer.
    /// </summary>
    public string Status { get; private set; } = StatusPending;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the figures of the planned transfer.
    /// </summary>
    /// <param name="transfer">The planned transfer.</param>
    /// <param name="reference">The payment reference.</param>
    public void Apply(PlannedTransfer transfer, string reference)
    {
        ArgumentNullException.ThrowIfNull(transfer);
        CreditorIban = transfer.CreditorIban;
        GrossAmount = transfer.GrossAmount;
        SkontoAmount = transfer.SkontoAmount;
        CreditNettedAmount = transfer.CreditNettedAmount;
        Amount = transfer.Amount;
        ItemsCount = transfer.ItemIds.Count;
        Reference = reference;
        Status = transfer.Amount > 0m ? StatusPending : StatusNetted;
    }

    /// <summary>
    /// Marks a pending transfer as made.
    /// </summary>
    public void MarkPaid()
    {
        if (string.Equals(Status, StatusPending, StringComparison.Ordinal))
        {
            Status = StatusPaid;
        }
    }
}
