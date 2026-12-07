// <copyright file="CustomerLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A movement of the sub-ledger of a customer (table "customer_ledger_entries"): an invoice, a credit note or a payment, with
/// the running balance of the customer after it. Entries are written by the ledger synchronizer from the posted documents.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="entryNumber">The number of the entry; it identifies the source document.</param>
/// <param name="entryDate">The date of the movement.</param>
/// <param name="entryType">The kind of movement, one of the "Type" values.</param>
public sealed class CustomerLedgerEntry(Guid customerId, string entryNumber, DateOnly entryDate, string entryType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The entry of an invoice (a debit).</summary>
    public const string TypeInvoice = "invoice";

    /// <summary>The entry of a credit note (a credit, already cleared).</summary>
    public const string TypeCreditNote = "credit_note";

    /// <summary>The entry of a payment (a credit, already cleared).</summary>
    public const string TypePayment = "payment";

    /// <summary>The status of an entry that is still to be collected.</summary>
    public const string StatusOpen = "open";

    /// <summary>The status of an entry collected in part.</summary>
    public const string StatusPartiallyCleared = "partially_cleared";

    /// <summary>The status of an entry that is settled.</summary>
    public const string StatusCleared = "cleared";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the invoice or credit note the entry belongs to.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the number of the entry.
    /// </summary>
    public string EntryNumber { get; } = entryNumber;

    /// <summary>
    /// Gets the date of the movement.
    /// </summary>
    public DateOnly EntryDate { get; } = entryDate;

    /// <summary>
    /// Gets the due date of an invoice entry.
    /// </summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Gets the kind of movement.
    /// </summary>
    public string EntryType { get; } = entryType;

    /// <summary>
    /// Gets the reference of the source document.
    /// </summary>
    public string? DocumentReference { get; private set; }

    /// <summary>
    /// Gets the debit amount.
    /// </summary>
    public decimal DebitAmount { get; private set; }

    /// <summary>
    /// Gets the credit amount.
    /// </summary>
    public decimal CreditAmount { get; private set; }

    /// <summary>
    /// Gets the balance of the customer after the entry.
    /// </summary>
    public decimal BalanceAfter { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the exchange rate.
    /// </summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>
    /// Gets the status, one of the "Status" values.
    /// </summary>
    public string Status { get; private set; } = StatusOpen;

    /// <summary>
    /// Gets the amount collected on the entry.
    /// </summary>
    public decimal ClearedAmount { get; private set; }

    /// <summary>
    /// Gets when the entry was settled.
    /// </summary>
    public DateTime? ClearedAt { get; private set; }

    /// <summary>
    /// Gets the journal entry of the general ledger that booked the document or the receipt, if any.
    /// </summary>
    public Guid? GlJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the amount still to be collected on the entry.
    /// </summary>
    public decimal OutstandingAmount => Math.Max(0m, DebitAmount - CreditAmount - ClearedAmount);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the journal entry of the general ledger.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when the document booked nothing.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => GlJournalEntryId = journalEntryId;

    /// <summary>
    /// Fills the amounts and the references of the entry; an entry that is only a credit is settled at once.
    /// </summary>
    /// <param name="details">The details of the entry.</param>
    public void Fill(CustomerLedgerEntryDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        InvoiceId = details.InvoiceId;
        DueDate = details.DueDate;
        DocumentReference = details.Reference;
        DebitAmount = details.Debit;
        CreditAmount = details.Credit;
        BalanceAfter = details.BalanceAfter;
        Currency = details.Currency;
        ExchangeRate = details.ExchangeRate;
        Notes = details.Notes;
        if (details.Credit > 0m && details.Debit == 0m)
        {
            Clear(details.Credit, at: null);
        }
    }

    /// <summary>
    /// Sets the amount collected on an invoice entry and derives the status.
    /// </summary>
    /// <param name="collected">The collected amount; it never exceeds the debit.</param>
    /// <param name="at">When the entry became settled, when it is.</param>
    public void Clear(decimal collected, DateTime? at)
    {
        ClearedAmount = Math.Min(DebitAmount > 0m ? DebitAmount : collected, Math.Max(0m, collected));
        var settled = DebitAmount > 0m ? ClearedAmount >= DebitAmount : CreditAmount > 0m;
        if (settled)
        {
            Status = StatusCleared;
            ClearedAt ??= at;
            return;
        }

        Status = ClearedAmount > 0m ? StatusPartiallyCleared : StatusOpen;
        ClearedAt = null;
    }
}
