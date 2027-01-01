// <copyright file="PassiveInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A document received from a supplier (table "passive_invoices"): a FatturaPA file, a scanned Swiss QR-bill or a record
/// of the accounts payable. The payment status follows the payments recorded against it.
/// </summary>
/// <param name="supplierId">The supplier contact.</param>
/// <param name="invoiceNumber">The number the supplier gave the document.</param>
/// <param name="date">The document date.</param>
public sealed class PassiveInvoice(Guid supplierId, string invoiceNumber, DateOnly date) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the short text columns.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the number the supplier gave the document.
    /// </summary>
    public string InvoiceNumber { get; } = CatalogText.Required(invoiceNumber, ShortTextMaxLength, nameof(invoiceNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; } = date;

    /// <summary>
    /// Gets the due date, when any.
    /// </summary>
    public DateOnly? DueDate { get; private set; }

    /// <summary>
    /// Gets the total of the document including VAT.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the SDI lot identifier.
    /// </summary>
    public string? SdiLotId { get; }

    /// <summary>
    /// Gets a value indicating whether the document was reconciled with the bank (it is fully paid).
    /// </summary>
    public bool IsReconciled { get; private set; }

    /// <summary>
    /// Gets the raw FatturaPA file (never exposed by the API).
    /// </summary>
    public string? XmlPayload { get; private set; }

    /// <summary>
    /// Gets the raw payload of the scanned Swiss QR-bill.
    /// </summary>
    public string? QrRawPayload { get; private set; }

    /// <summary>
    /// Gets the FatturaPA document type (TD01, TD04 for a credit note, and so on).
    /// </summary>
    public string DocumentType { get; private set; } = PassiveInvoiceStatuses.InvoiceDocumentType;

    /// <summary>
    /// Gets the net total.
    /// </summary>
    public decimal TotalNet { get; private set; }

    /// <summary>
    /// Gets the total VAT.
    /// </summary>
    public decimal TotalTax { get; private set; }

    /// <summary>
    /// Gets the VAT the buyer pays to the tax authority under split payment.
    /// </summary>
    public decimal SplitPaymentTaxAmount { get; private set; }

    /// <summary>
    /// Gets the stamp duty of the document.
    /// </summary>
    public decimal StampDutyAmount { get; private set; }

    /// <summary>
    /// Gets the total withholding tax, paid to the tax authority instead of the supplier.
    /// </summary>
    public decimal WithholdingTaxAmount { get; private set; }

    /// <summary>
    /// Gets the withholdings of the document as a JSON array, or <see langword="null"/>.
    /// </summary>
    public string? Withholdings { get; private set; }

    /// <summary>
    /// Gets the payment status (see <see cref="PassiveInvoiceStatuses"/>).
    /// </summary>
    public string PaymentStatus { get; private set; } = PassiveInvoiceStatuses.Unpaid;

    /// <summary>
    /// Gets the amount paid so far.
    /// </summary>
    public decimal TotalPaid { get; private set; }

    /// <summary>
    /// Gets the hash that identifies the document, so it is registered once.
    /// </summary>
    public string? DocumentHash { get; private set; }

    /// <summary>
    /// Gets the name of the SDI file the document came in.
    /// </summary>
    public string? SdiFileName { get; private set; }

    /// <summary>
    /// Gets the ledger entry that posted the document, or <see langword="null"/> while it is not posted.
    /// </summary>
    public Guid? GlJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the exchange rate to the accounting currency, when stated.
    /// </summary>
    public decimal? ExchangeRate { get; private set; }

    /// <summary>
    /// Gets the declaration of intent the document is covered by (owned by the VAT module, not ported yet).
    /// </summary>
    public Guid? DeclarationOfIntentId { get; }

    /// <summary>
    /// Gets the cost account of the document.
    /// </summary>
    public Guid? CostAccountId { get; private set; }

    /// <summary>
    /// Gets where the cost account comes from (see <see cref="PassiveInvoiceStatuses.CostSourceRule"/>).
    /// </summary>
    public string? CostAccountSource { get; private set; }

    /// <summary>
    /// Gets the approval status (see <see cref="PassiveInvoiceStatuses"/>).
    /// </summary>
    public string ApprovalStatus { get; private set; } = PassiveInvoiceStatuses.ApprovalNotRequired;

    /// <summary>
    /// Gets the cost center (owned by the controlling module, not ported yet).
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the latest approval workflow instance.
    /// </summary>
    public Guid? ApprovalWorkflowInstanceId { get; private set; }

    /// <summary>
    /// Gets the user who submitted the document for approval.
    /// </summary>
    public Guid? ApprovalSubmittedBy { get; private set; }

    /// <summary>
    /// Gets the time the approval was decided.
    /// </summary>
    public DateTime? ApprovalDecidedAt { get; private set; }

    /// <summary>
    /// Gets the purchase order the document was matched to.
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }

    /// <summary>
    /// Gets the outcome of the three-way match.
    /// </summary>
    public string? MatchStatus { get; private set; }

    /// <summary>
    /// Gets the approval status the document had before the three-way match blocked it.
    /// </summary>
    public string? ApprovalStatusBeforeBlock { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the document is a supplier credit note.
    /// </summary>
    public bool IsCreditNote => string.Equals(DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal);

    /// <summary>
    /// Gets what is paid to the supplier: the total less the withholding (paid to the tax authority) and, under split
    /// payment, less the VAT.
    /// </summary>
    public decimal AmountDue => Math.Round(TotalAmount - WithholdingTaxAmount - SplitPaymentTaxAmount, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets what is left to pay.
    /// </summary>
    public decimal OpenAmount => Math.Round(AmountDue - TotalPaid, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets a value indicating whether the approval status blocks the payment.
    /// </summary>
    public bool IsPaymentBlocked => PassiveInvoiceStatuses.PaymentBlocking.Contains(ApprovalStatus, StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the type and the currency of the document.
    /// </summary>
    /// <param name="documentType">The FatturaPA document type.</param>
    /// <param name="currency">The ISO 4217 code (three characters).</param>
    /// <exception cref="ArgumentOutOfRangeException">The currency does not have three characters.</exception>
    public void SetKind(string documentType, string currency)
    {
        DocumentType = CatalogText.Required(documentType, 10, nameof(documentType));
        var trimmed = CatalogText.Required(currency, 3, nameof(currency));
        Currency = trimmed.Length == 3
            ? trimmed.ToUpperInvariant()
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have exactly three characters.");
    }

    /// <summary>
    /// Sets the due date and the exchange rate.
    /// </summary>
    /// <param name="dueDate">The due date, or <see langword="null"/>.</param>
    /// <param name="exchangeRate">The exchange rate (greater than zero), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is not greater than zero.</exception>
    public void SetTerms(DateOnly? dueDate, decimal? exchangeRate)
    {
        if (exchangeRate is <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(exchangeRate), exchangeRate, "The exchange rate must be greater than zero.");
        }

        DueDate = dueDate;
        ExchangeRate = exchangeRate;
    }

    /// <summary>
    /// Stores the amounts of the document.
    /// </summary>
    /// <param name="totalAmount">The total including VAT.</param>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="splitPaymentTax">The VAT paid under split payment.</param>
    /// <param name="stampDuty">The stamp duty.</param>
    /// <param name="withholdingTax">The total withholding tax.</param>
    public void SetAmounts(decimal totalAmount, decimal totalNet, decimal totalTax, decimal splitPaymentTax, decimal stampDuty, decimal withholdingTax)
    {
        TotalAmount = totalAmount;
        TotalNet = totalNet;
        TotalTax = totalTax;
        SplitPaymentTaxAmount = splitPaymentTax;
        StampDutyAmount = stampDuty;
        WithholdingTaxAmount = withholdingTax;
    }

    /// <summary>
    /// Stores where the document came from.
    /// </summary>
    /// <param name="documentHash">The hash that identifies the document.</param>
    /// <param name="sdiFileName">The name of the SDI file, or <see langword="null"/>.</param>
    /// <param name="xmlPayload">The raw FatturaPA file, or <see langword="null"/>.</param>
    /// <param name="qrRawPayload">The raw Swiss QR-bill payload, or <see langword="null"/>.</param>
    public void SetSource(string? documentHash, string? sdiFileName, string? xmlPayload, string? qrRawPayload)
    {
        DocumentHash = CatalogText.Optional(documentHash, ShortTextMaxLength, nameof(documentHash));
        SdiFileName = CatalogText.Optional(sdiFileName, ShortTextMaxLength, nameof(sdiFileName));
        XmlPayload = xmlPayload;
        QrRawPayload = qrRawPayload;
    }

    /// <summary>
    /// Stores the withholdings of the document as a JSON array.
    /// </summary>
    /// <param name="withholdings">The JSON array, or <see langword="null"/> when there is none.</param>
    public void SetWithholdings(string? withholdings) => Withholdings = withholdings;

    /// <summary>
    /// Assigns the cost account of the document.
    /// </summary>
    /// <param name="costAccountId">The cost account.</param>
    /// <param name="source">Where the account comes from.</param>
    public void SetCostAccount(Guid costAccountId, string source)
    {
        CostAccountId = costAccountId;
        CostAccountSource = CatalogText.Required(source, 20, nameof(source));
    }

    /// <summary>
    /// Re-derives the paid total and the payment status from what was paid so far.
    /// </summary>
    /// <param name="totalPaid">The amount paid (payments that settle the supply, bank fees excluded).</param>
    public void ApplyPaid(decimal totalPaid)
    {
        TotalPaid = totalPaid;
        PaymentStatus = totalPaid switch
        {
            <= 0m => PassiveInvoiceStatuses.Unpaid,
            _ when totalPaid >= AmountDue => PassiveInvoiceStatuses.Paid,
            _ => PassiveInvoiceStatuses.PartiallyPaid,
        };
        IsReconciled = string.Equals(PaymentStatus, PassiveInvoiceStatuses.Paid, StringComparison.Ordinal);
    }

    /// <summary>
    /// Ties the document to the purchase order it was matched with.
    /// </summary>
    /// <param name="purchaseOrderId">The purchase order.</param>
    public void LinkPurchaseOrder(Guid purchaseOrderId) => PurchaseOrderId = purchaseOrderId;

    /// <summary>
    /// Records the outcome of a match without touching the payment block.
    /// </summary>
    /// <param name="matchStatus">The outcome.</param>
    public void RecordMatchStatus(string matchStatus) => MatchStatus = CatalogText.Required(matchStatus, 50, nameof(matchStatus));

    /// <summary>
    /// Blocks the payment because the match failed, keeping the approval status aside.
    /// </summary>
    /// <param name="matchStatus">The outcome of the match.</param>
    public void BlockForMatch(string matchStatus)
    {
        MatchStatus = CatalogText.Required(matchStatus, 50, nameof(matchStatus));
        ApprovalStatusBeforeBlock = string.Equals(ApprovalStatus, PassiveInvoiceStatuses.ApprovalMatchBlocked, StringComparison.Ordinal)
            ? ApprovalStatusBeforeBlock
            : ApprovalStatus;
        ApprovalStatus = PassiveInvoiceStatuses.ApprovalMatchBlocked;
    }

    /// <summary>
    /// Lifts the block of the match: the document gets back the approval status it had.
    /// </summary>
    /// <param name="matchStatus">The outcome of the match.</param>
    public void ReleaseMatchBlock(string matchStatus)
    {
        MatchStatus = CatalogText.Required(matchStatus, 50, nameof(matchStatus));
        if (string.Equals(ApprovalStatus, PassiveInvoiceStatuses.ApprovalMatchBlocked, StringComparison.Ordinal))
        {
            ApprovalStatus = ApprovalStatusBeforeBlock ?? PassiveInvoiceStatuses.ApprovalNotRequired;
        }

        ApprovalStatusBeforeBlock = null;
    }

    /// <summary>
    /// Starts the approval of the document: the payment waits for the decision.
    /// </summary>
    /// <param name="costCenterId">The cost center the approval was submitted for.</param>
    /// <param name="submittedBy">Who submitted the document.</param>
    public void StartApproval(Guid? costCenterId, Guid? submittedBy)
    {
        CostCenterId = costCenterId ?? CostCenterId;
        ApprovalStatus = PassiveInvoiceStatuses.ApprovalInApproval;
        ApprovalSubmittedBy = submittedBy;
        ApprovalDecidedAt = null;
    }

    /// <summary>
    /// Clears the approval at once: nothing has to be approved.
    /// </summary>
    /// <param name="costCenterId">The cost center the approval was submitted for.</param>
    /// <param name="submittedBy">Who submitted the document.</param>
    /// <param name="at">When.</param>
    public void ClearApproval(Guid? costCenterId, Guid? submittedBy, DateTime at)
    {
        CostCenterId = costCenterId ?? CostCenterId;
        ApprovalStatus = PassiveInvoiceStatuses.ApprovalNotRequired;
        ApprovalSubmittedBy = submittedBy;
        ApprovalDecidedAt = at;
    }

    /// <summary>
    /// Makes a new document wait for a submission to the approval: its payment waits too.
    /// </summary>
    public void AwaitSubmission() => ApprovalStatus = PassiveInvoiceStatuses.ApprovalPending;

    /// <summary>
    /// Links the approval workflow instance the document waits for.
    /// </summary>
    /// <param name="instanceId">The instance.</param>
    public void AttachWorkflow(Guid instanceId) => ApprovalWorkflowInstanceId = instanceId;

    /// <summary>
    /// Records the decision of the approval. While the three-way match blocks the document, the decision is kept for when
    /// the block is lifted.
    /// </summary>
    /// <param name="approved">Whether the document was approved.</param>
    /// <param name="at">When.</param>
    public void DecideApproval(bool approved, DateTime at)
    {
        MoveApproval(approved ? PassiveInvoiceStatuses.ApprovalApproved : PassiveInvoiceStatuses.ApprovalRejected);
        ApprovalDecidedAt = at;
    }

    /// <summary>
    /// Gives back to "pending" a document whose approval ended without a decision.
    /// </summary>
    public void ResetApproval() => MoveApproval(PassiveInvoiceStatuses.ApprovalPending);

    /// <summary>
    /// Marks the document as paid without a payment (nothing was left to pay).
    /// </summary>
    public void MarkPaid() => PaymentStatus = PassiveInvoiceStatuses.Paid;

    /// <summary>
    /// Links the ledger entry that posted the document.
    /// </summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkJournalEntry(Guid journalEntryId) => GlJournalEntryId = journalEntryId;

    private void MoveApproval(string status)
    {
        var blocked = string.Equals(ApprovalStatus, PassiveInvoiceStatuses.ApprovalMatchBlocked, StringComparison.Ordinal);
        var current = blocked ? ApprovalStatusBeforeBlock : ApprovalStatus;
        if (!string.Equals(current, PassiveInvoiceStatuses.ApprovalInApproval, StringComparison.Ordinal))
        {
            return;
        }

        if (blocked)
        {
            ApprovalStatusBeforeBlock = status;
        }
        else
        {
            ApprovalStatus = status;
        }
    }
}
