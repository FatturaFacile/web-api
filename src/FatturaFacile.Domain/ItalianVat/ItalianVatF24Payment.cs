// <copyright file="ItalianVatF24Payment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The withholdings of one month and tax code to pay with the F24 (Laravel table "it_f24_payments").
/// </summary>
/// <param name="year">The year.</param>
/// <param name="month">The month.</param>
/// <param name="taxCode">The codice tributo.</param>
public sealed class ItalianVatF24Payment(int year, int month, string taxCode) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the tax code.</summary>
    public const int TaxCodeMaxLength = 10;

    /// <summary>The maximum length of the reference.</summary>
    public const int ReferenceMaxLength = 40;

    /// <summary>The maximum length of the status.</summary>
    public const int StatusMaxLength = 20;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the month.</summary>
    public int Month { get; } = month;

    /// <summary>Gets the codice tributo.</summary>
    public string TaxCode { get; } = taxCode;

    /// <summary>Gets the amount due.</summary>
    public decimal AmountDue { get; private set; }

    /// <summary>Gets the amount paid.</summary>
    public decimal AmountPaid { get; private set; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>Gets the date of the last payment.</summary>
    public DateOnly? PaidAt { get; private set; }

    /// <summary>Gets the reference of the F24.</summary>
    public string? Reference { get; private set; }

    /// <summary>Gets the withholding settlement the amount comes from.</summary>
    public Guid? WithholdingSettlementId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = ItalianVatF24Statuses.Due;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Aligns the amount due with a withholding settlement. What was already recorded as paid is kept; a settlement paid
    /// in the ledger counts as paid in full on its payment date.
    /// </summary>
    /// <param name="settlementId">The settlement.</param>
    /// <param name="amountDue">The amount due.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="settledInLedger">Whether the ledger paid the settlement.</param>
    /// <param name="ledgerPaymentDate">The payment date of the settlement.</param>
    public void Align(Guid settlementId, decimal amountDue, DateOnly dueDate, bool settledInLedger, DateOnly? ledgerPaymentDate)
    {
        WithholdingSettlementId = settlementId;
        AmountDue = amountDue;
        DueDate = dueDate;
        if (settledInLedger && AmountPaid <= 0m)
        {
            AmountPaid = amountDue;
        }

        if (settledInLedger)
        {
            PaidAt ??= ledgerPaymentDate;
        }

        Status = StatusOf(AmountDue, AmountPaid);
    }

    /// <summary>Records a payment: amounts add up, and more than due is flagged as overpaid.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="paidAt">The payment date.</param>
    /// <param name="reference">The reference; <see langword="null"/> keeps the current one.</param>
    public void RecordPayment(decimal amount, DateOnly paidAt, string? reference)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        AmountPaid = Math.Round(AmountPaid + amount, 2, MidpointRounding.AwayFromZero);
        PaidAt = paidAt;
        Reference = reference ?? Reference;
        Status = StatusOf(AmountDue, AmountPaid);
    }

    private static string StatusOf(decimal due, decimal paid)
    {
        if (paid <= 0m)
        {
            return ItalianVatF24Statuses.Due;
        }

        var settled = paid > due ? ItalianVatF24Statuses.Overpaid : ItalianVatF24Statuses.Paid;
        return paid < due ? ItalianVatF24Statuses.Partial : settled;
    }
}
