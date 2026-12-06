// <copyright file="PayableOpenItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// One open item of the supplier ledger (table "ap_open_items"): an invoice we owe, or a credit note the supplier owes us, on one
/// due date. The amounts are always positive and the kind gives the direction. The open amount is what is still to settle: the
/// original amount less the payments, the cash discounts and the credit notes offset.
/// </summary>
/// <param name="supplierId">The supplier (a contact).</param>
/// <param name="passiveInvoiceId">The received supplier document the item mirrors, or <see langword="null"/> for a manual item.</param>
public sealed class PayableOpenItem(Guid supplierId, Guid? passiveInvoiceId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the short text columns.</summary>
    public const int ShortTextMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; private set; } = supplierId;

    /// <summary>
    /// Gets the received supplier document the item mirrors.
    /// </summary>
    public Guid? PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets where the item comes from (see <see cref="PayableSources"/>).
    /// </summary>
    public string Source { get; private set; } = PayableSources.ElectronicXml;

    /// <summary>
    /// Gets the direction of the item (see <see cref="PayableKinds"/>).
    /// </summary>
    public string Kind { get; private set; } = PayableKinds.Invoice;

    /// <summary>
    /// Gets the number of the document.
    /// </summary>
    public string DocumentNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly DocumentDate { get; private set; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the original amount.
    /// </summary>
    public decimal OriginalAmount { get; private set; }

    /// <summary>
    /// Gets what was paid, cash discounts and credit notes included.
    /// </summary>
    public decimal PaidAmount { get; private set; }

    /// <summary>
    /// Gets the cash discount taken so far.
    /// </summary>
    public decimal DiscountTakenAmount { get; private set; }

    /// <summary>
    /// Gets what is still to settle.
    /// </summary>
    public decimal OpenAmount { get; private set; }

    /// <summary>
    /// Gets the IBAN to pay.
    /// </summary>
    public string? CreditorIban { get; private set; }

    /// <summary>
    /// Gets the status (see <see cref="PayableItemStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = PayableItemStatuses.Open;

    /// <summary>
    /// Gets the status the item had before it was put on hold.
    /// </summary>
    public string? StatusBeforeHold { get; private set; }

    /// <summary>
    /// Gets the reason of the current hold.
    /// </summary>
    public string? HoldReason { get; private set; }

    /// <summary>
    /// Gets when the item was put on hold.
    /// </summary>
    public DateTime? HeldAt { get; private set; }

    /// <summary>
    /// Gets the user who put the item on hold.
    /// </summary>
    public Guid? HeldBy { get; private set; }

    /// <summary>
    /// Gets the cash discount percentage set on the document, overriding the supplier terms.
    /// </summary>
    public decimal? SkontoPercentage { get; private set; }

    /// <summary>
    /// Gets the days within which the document discount applies.
    /// </summary>
    public int? SkontoDays { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item is a supplier credit note.
    /// </summary>
    public bool IsCreditNote => string.Equals(Kind, PayableKinds.CreditNote, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the item is in dispute or under administrative block.
    /// </summary>
    public bool IsHeld => PayableItemStatuses.IsHold(Status);

    /// <summary>
    /// Gets a value indicating whether something is left to settle.
    /// </summary>
    public bool HasOpenBalance => OpenAmount > 0m;

    /// <summary>
    /// Gets a value indicating whether the supplier was already paid something on the item.
    /// </summary>
    public bool IsPartiallyPaid => PaidAmount > 0m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the document the item mirrors.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="source">Where the item comes from.</param>
    /// <param name="kind">The direction of the item.</param>
    /// <param name="documentNumber">The number of the document.</param>
    /// <param name="documentDate">The document date.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="currency">The currency.</param>
    public void Describe(Guid supplier, string source, string kind, string documentNumber, DateOnly documentDate, DateOnly dueDate, string currency)
    {
        SupplierId = supplier;
        Source = source;
        Kind = kind;
        DocumentNumber = documentNumber;
        DocumentDate = documentDate;
        DueDate = dueDate;
        Currency = currency;
    }

    /// <summary>
    /// Stores the amounts and the status worked out from the document.
    /// </summary>
    /// <param name="original">The original amount.</param>
    /// <param name="paid">What was paid.</param>
    /// <param name="discount">The cash discount taken.</param>
    /// <param name="open">What is left.</param>
    /// <param name="status">The status.</param>
    public void ApplyLedger(decimal original, decimal paid, decimal discount, decimal open, string status)
    {
        OriginalAmount = original;
        PaidAmount = paid;
        DiscountTakenAmount = discount;
        OpenAmount = open;
        Status = status;
    }

    /// <summary>
    /// Sets the IBAN to pay.
    /// </summary>
    /// <param name="iban">The normalized IBAN, or <see langword="null"/>.</param>
    public void SetCreditorIban(string? iban) => CreditorIban = iban;

    /// <summary>
    /// Sets the cash discount terms of the document and its notes.
    /// </summary>
    /// <param name="percentage">The discount percentage, or <see langword="null"/> to use the supplier terms.</param>
    /// <param name="days">The days within which it applies, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetTerms(decimal? percentage, int? days, string? notes)
    {
        SkontoPercentage = percentage;
        SkontoDays = days;
        Notes = notes;
    }

    /// <summary>
    /// Moves the item to a status.
    /// </summary>
    /// <param name="status">The new status.</param>
    public void MoveTo(string status) => Status = status;

    /// <summary>
    /// Puts the item in dispute or under administrative block.
    /// </summary>
    /// <param name="hold">The hold status ("disputed" or "blocked").</param>
    /// <param name="reason">The audited reason.</param>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    public void PutOnHold(string hold, string reason, DateTime at, Guid? by)
    {
        StatusBeforeHold = Status;
        Status = hold;
        HoldReason = reason;
        HeldAt = at;
        HeldBy = by;
    }

    /// <summary>
    /// Lifts the hold and moves the item to a status.
    /// </summary>
    /// <param name="status">The status after the release.</param>
    public void ReleaseHold(string status)
    {
        Status = status;
        StatusBeforeHold = null;
        HoldReason = null;
        HeldAt = null;
        HeldBy = null;
    }

    /// <summary>
    /// Forgets that the item was reserved before its hold (the run that reserved it is gone).
    /// </summary>
    public void ForgetReservedStatusBeforeHold() => StatusBeforeHold = PayableItemStatuses.Open;

    /// <summary>
    /// Settles part of a manual item, which is not in the ledger: only its own balance changes.
    /// </summary>
    /// <param name="amount">The amount settled.</param>
    /// <param name="discount">The cash discount part of it.</param>
    public void ApplyManualSettlement(decimal amount, decimal discount)
    {
        PaidAmount = PayableMoney.Round(PaidAmount + amount);
        DiscountTakenAmount = PayableMoney.Round(DiscountTakenAmount + discount);
        OpenAmount = PayableMoney.Round(OriginalAmount - PaidAmount);
    }

    /// <summary>
    /// Gets the whole days past the due date, negative while the item is not yet due.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <returns>The days past due.</returns>
    public int DaysPastDue(DateOnly today) => today.DayNumber - DueDate.DayNumber;
}
