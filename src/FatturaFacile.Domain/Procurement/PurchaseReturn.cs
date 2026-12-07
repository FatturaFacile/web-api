// <copyright file="PurchaseReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// Goods sent back to a supplier (table "purchase_returns"): the returned lines, and the credit note or the replacement
/// the supplier owes for them.
/// </summary>
/// <param name="purchaseOrderId">The order the goods were received for.</param>
/// <param name="supplierId">The supplier the goods go back to.</param>
/// <param name="returnNumber">The number of the return.</param>
/// <param name="returnDate">The day of the return.</param>
/// <param name="returnedByUserId">The user who returned the goods.</param>
public sealed class PurchaseReturn(Guid purchaseOrderId, Guid supplierId, string returnNumber, DateOnly returnDate, Guid returnedByUserId)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the reference of a credit note.
    /// </summary>
    public const int CreditNoteReferenceMaxLength = 100;

    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the order the goods were received for.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the receipt the goods come from, when the request named one.
    /// </summary>
    public Guid? PurchaseReceiptId { get; private set; }

    /// <summary>
    /// Gets the supplier the goods go back to.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the number of the return.
    /// </summary>
    public string ReturnNumber { get; } = CatalogText.Required(returnNumber, 255, nameof(returnNumber));

    /// <summary>
    /// Gets the day of the return.
    /// </summary>
    public DateOnly ReturnDate { get; } = returnDate;

    /// <summary>
    /// Gets the user who returned the goods.
    /// </summary>
    public Guid ReturnedByUserId { get; } = returnedByUserId;

    /// <summary>
    /// Gets the status (see <see cref="PurchaseReturnStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = PurchaseReturnStatuses.Draft;

    /// <summary>
    /// Gets the value of the returned goods at the order prices.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the reason of the return.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the moment the credit note was requested.
    /// </summary>
    public DateTime? CreditNoteRequestedAt { get; private set; }

    /// <summary>
    /// Gets the reference of the credit note of the supplier.
    /// </summary>
    public string? CreditNoteReference { get; private set; }

    /// <summary>
    /// Gets the received credit note document.
    /// </summary>
    public Guid? CreditNotePassiveInvoiceId { get; private set; }

    /// <summary>
    /// Gets the journal entry of the credit note, or <see langword="null"/> until it is booked.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the return waits for the credit note of the supplier.
    /// </summary>
    public bool AwaitsCreditNote => string.Equals(Status, PurchaseReturnStatuses.CreditRequested, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Opens the return: a credit return asks the supplier for a credit note at once, a replacement return for new goods.
    /// </summary>
    /// <param name="credit"><see langword="true"/> for a credit return, <see langword="false"/> for a replacement.</param>
    /// <param name="receiptId">The receipt the goods come from, or <see langword="null"/>.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <param name="at">The moment of the request.</param>
    public void Open(bool credit, Guid? receiptId, string? reason, string? notes, DateTime at)
    {
        PurchaseReceiptId = receiptId;
        Status = credit ? PurchaseReturnStatuses.CreditRequested : PurchaseReturnStatuses.ReplacementRequested;
        CreditNoteRequestedAt = credit ? at : null;
        Reason = CatalogText.Optional(reason, ReasonMaxLength, nameof(reason));
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Links the credit note of the supplier to the return, which becomes credited.
    /// </summary>
    /// <param name="passiveInvoiceId">The received credit note document, or <see langword="null"/>.</param>
    /// <param name="reference">The reference of the credit note, or <see langword="null"/>.</param>
    public void RecordCreditNote(Guid? passiveInvoiceId, string? reference)
    {
        Status = PurchaseReturnStatuses.Credited;
        CreditNotePassiveInvoiceId = passiveInvoiceId;
        CreditNoteReference = CatalogText.Optional(reference, 255, nameof(reference));
    }

    /// <summary>
    /// Stores the value of the returned goods.
    /// </summary>
    /// <param name="total">The total at the order prices.</param>
    public void SetTotal(decimal total) => TotalAmount = total;

    /// <summary>
    /// Links the journal entry of the credit note.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when nothing was booked.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;
}
