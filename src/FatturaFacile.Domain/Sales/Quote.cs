// <copyright file="Quote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A sales quote sent to a customer (table "quotes"). The number comes from the gapless series of the tenant, the totals
/// are computed from the lines, and the status follows <see cref="QuoteStatus.Machine"/>.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="quoteNumber">The number taken from the quote series.</param>
/// <param name="date">The document date.</param>
/// <param name="currency">The ISO 4217 currency code (three characters).</param>
public sealed class Quote(Guid contactId, string quoteNumber, DateOnly date, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The code of an invalid status change.
    /// </summary>
    public const string InvalidStatusTransitionCode = "invalid_status_transition";

    /// <summary>
    /// The maximum length of the quote number, the signer and the commercial terms.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes and the revision notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of the custom text.
    /// </summary>
    public const int CustomTextMaxLength = 5000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; private set; } = contactId;

    /// <summary>
    /// Gets the number taken from the quote series.
    /// </summary>
    public string QuoteNumber { get; } = CatalogText.Required(quoteNumber, ShortTextMaxLength, nameof(quoteNumber));

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly Date { get; private set; } = date;

    /// <summary>
    /// Gets the last day the quote is valid, when limited.
    /// </summary>
    public DateOnly? ValidUntil { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the total of the lines before discounts and taxes.
    /// </summary>
    public decimal Subtotal { get; private set; }

    /// <summary>
    /// Gets the total line discount.
    /// </summary>
    public decimal DiscountAmount { get; private set; }

    /// <summary>
    /// Gets the net total after discounts.
    /// </summary>
    public decimal TotalNet { get; private set; }

    /// <summary>
    /// Gets the total VAT.
    /// </summary>
    public decimal TotalTax { get; private set; }

    /// <summary>
    /// Gets the grand total including VAT.
    /// </summary>
    public decimal TotalGross { get; private set; }

    /// <summary>
    /// Gets the workflow status (see <see cref="QuoteStatus"/>).
    /// </summary>
    public string Status { get; private set; } = QuoteStatus.Draft;

    /// <summary>
    /// Gets the notes shown on the document.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the free text printed on the document.
    /// </summary>
    public string? CustomText { get; private set; }

    /// <summary>
    /// Gets the signature image (base64 PNG), when the customer signed.
    /// </summary>
    public string? SignatureData { get; private set; }

    /// <summary>
    /// Gets the time the customer signed.
    /// </summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>
    /// Gets the name of the signer.
    /// </summary>
    public string? SignedBy { get; private set; }

    /// <summary>
    /// Gets the discount policy applied to the quote.
    /// </summary>
    public Guid? DiscountPolicyId { get; private set; }

    /// <summary>
    /// Gets the price list the quote was priced with.
    /// </summary>
    public Guid? PriceListId { get; private set; }

    /// <summary>
    /// Gets the payment terms.
    /// </summary>
    public string? PaymentTerms { get; private set; }

    /// <summary>
    /// Gets the shipping terms.
    /// </summary>
    public string? ShippingTerms { get; private set; }

    /// <summary>
    /// Gets the revision number, starting at 1.
    /// </summary>
    public int RevisionNumber { get; private set; } = 1;

    /// <summary>
    /// Gets the approval workflow instance (owned by the approval flow, not ported yet).
    /// </summary>
    public Guid? WorkflowInstanceId { get; }

    /// <summary>
    /// Gets the user who approved the quote.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the approval time.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the sales order created from the quote.
    /// </summary>
    public Guid? ConvertedToOrderId { get; private set; }

    /// <summary>
    /// Gets the quote this revision replaces.
    /// </summary>
    public Guid? RevisionOfQuoteId { get; private set; }

    /// <summary>
    /// Gets the time a newer revision replaced the quote.
    /// </summary>
    public DateTime? SupersededAt { get; private set; }

    /// <summary>
    /// Gets the identifier shared by every revision of the same quote.
    /// </summary>
    public Guid? QuoteGroupUuid { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the latest revision of its group.
    /// </summary>
    public bool IsCurrentRevision { get; private set; } = true;

    /// <summary>
    /// Gets the reason of the revision.
    /// </summary>
    public string? RevisionNotes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the customer may choose among the optional lines.
    /// </summary>
    public bool AllowOptionalSelection { get; private set; }

    /// <summary>
    /// Gets the locale the document is frozen in.
    /// </summary>
    public string? Locale { get; private set; }

    /// <summary>
    /// Gets the print template of the document.
    /// </summary>
    public Guid? PrintTemplateId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the quote can still be revised or expired.
    /// </summary>
    public bool IsOpen => QuoteStatus.IsOpen(Status);

    /// <summary>
    /// Gets a value indicating whether the customer already signed the quote.
    /// </summary>
    public bool IsSigned => SignedAt is not null;

    /// <summary>
    /// Chooses or clears the print template of the document.
    /// </summary>
    /// <param name="printTemplateId">The template.</param>
    public void AssignPrintTemplate(Guid? printTemplateId) => PrintTemplateId = printTemplateId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the print language of the document.</summary>
    /// <param name="locale">The locale code.</param>
    public void SetLocale(string? locale) => Locale = Catalog.CatalogText.Optional(locale, 10, nameof(locale));

    /// <summary>
    /// Changes the customer.
    /// </summary>
    /// <param name="contactId">The customer contact.</param>
    public void ChangeContact(Guid contactId) => ContactId = contactId;

    /// <summary>
    /// Changes the document date.
    /// </summary>
    /// <param name="date">The date.</param>
    public void ChangeDate(DateOnly date) => Date = date;

    /// <summary>
    /// Changes the currency.
    /// </summary>
    /// <param name="currency">The ISO 4217 code (three characters).</param>
    public void ChangeCurrency(string currency) => Currency = NormalizeCurrency(currency);

    /// <summary>
    /// Sets the last day the quote is valid.
    /// </summary>
    /// <param name="validUntil">The date, or <see langword="null"/> for an unlimited validity.</param>
    public void SetValidUntil(DateOnly? validUntil) => ValidUntil = validUntil;

    /// <summary>
    /// Sets the printed texts.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <param name="customText">The custom text, or <see langword="null"/>.</param>
    public void SetTexts(string? notes, string? customText)
    {
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        CustomText = CatalogText.Optional(customText, CustomTextMaxLength, nameof(customText));
    }

    /// <summary>
    /// Sets the revision notes.
    /// </summary>
    /// <param name="revisionNotes">The notes, or <see langword="null"/>.</param>
    public void SetRevisionNotes(string? revisionNotes) =>
        RevisionNotes = CatalogText.Optional(revisionNotes, NotesMaxLength, nameof(revisionNotes));

    /// <summary>
    /// Allows or forbids the customer to choose among the optional lines.
    /// </summary>
    /// <param name="allowed">The new state.</param>
    public void SetAllowOptionalSelection(bool allowed) => AllowOptionalSelection = allowed;

    /// <summary>
    /// Sets the commercial references of the quote.
    /// </summary>
    /// <param name="priceListId">The price list, or <see langword="null"/>.</param>
    /// <param name="discountPolicyId">The discount policy, or <see langword="null"/>.</param>
    /// <param name="paymentTerms">The payment terms, or <see langword="null"/>.</param>
    /// <param name="shippingTerms">The shipping terms, or <see langword="null"/>.</param>
    public void SetCommercialTerms(Guid? priceListId, Guid? discountPolicyId, string? paymentTerms, string? shippingTerms)
    {
        PriceListId = priceListId;
        DiscountPolicyId = discountPolicyId;
        PaymentTerms = CatalogText.Optional(paymentTerms, ShortTextMaxLength, nameof(paymentTerms));
        ShippingTerms = CatalogText.Optional(shippingTerms, ShortTextMaxLength, nameof(shippingTerms));
    }

    /// <summary>
    /// Stores the totals computed from the billable lines.
    /// </summary>
    /// <param name="subtotal">The total before discounts and taxes.</param>
    /// <param name="discountAmount">The total discount.</param>
    /// <param name="totalNet">The net total.</param>
    /// <param name="totalTax">The total VAT.</param>
    /// <param name="totalGross">The grand total.</param>
    public void SetTotals(decimal subtotal, decimal discountAmount, decimal totalNet, decimal totalTax, decimal totalGross)
    {
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        TotalNet = totalNet;
        TotalTax = totalTax;
        TotalGross = totalGross;
    }

    /// <summary>
    /// Moves the quote to another status; staying in the same status is allowed.
    /// </summary>
    /// <param name="status">The target status.</param>
    /// <exception cref="BusinessRuleViolationException">The state machine does not allow the move.</exception>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        if (!QuoteStatus.Machine.Allows(Status, status))
        {
            throw new BusinessRuleViolationException(
                InvalidStatusTransitionCode,
                $"A quote cannot move from {Status} to {status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = status });
        }

        Status = status;
    }

    /// <summary>
    /// Records the signature of the customer and accepts the quote.
    /// </summary>
    /// <param name="signedBy">The name of the signer.</param>
    /// <param name="signatureData">The signature image (base64 PNG), or null for a typed signature.</param>
    /// <param name="at">The signing time.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be accepted from its status.</exception>
    public void Sign(string signedBy, string? signatureData, DateTime at)
    {
        var signer = CatalogText.Required(signedBy, ShortTextMaxLength, nameof(signedBy));
        ChangeStatus(QuoteStatus.Accepted);
        SignedBy = signer;
        SignatureData = signatureData;
        SignedAt = at;
    }

    /// <summary>
    /// Puts the quote up for internal approval (draft to pending approval).
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The quote cannot wait for approval from its status.</exception>
    public void SubmitForApproval() => ChangeStatus(QuoteStatus.PendingApproval);

    /// <summary>
    /// Approves the quote internally and records who approved it and when.
    /// </summary>
    /// <param name="approvedBy">The approving user, or <see langword="null"/> when unknown.</param>
    /// <param name="at">The approval time.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be approved from its status.</exception>
    public void Approve(Guid? approvedBy, DateTime at)
    {
        ChangeStatus(QuoteStatus.Approved);
        ApprovedBy = approvedBy;
        ApprovedAt = at;
    }

    /// <summary>
    /// Rejects the quote and keeps the reason, when given, at the end of its notes.
    /// </summary>
    /// <param name="reason">The reason of the rejection, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be rejected from its status.</exception>
    public void Reject(string? reason)
    {
        ChangeStatus(QuoteStatus.Rejected);
        if (!string.IsNullOrEmpty(reason))
        {
            Notes = $"{Notes}\nRejection reason: {reason}".Trim();
        }
    }

    /// <summary>
    /// Accepts the quote on behalf of the customer; the signature time is kept when the quote was signed before.
    /// </summary>
    /// <param name="at">The acceptance time, used as signature time when the quote has none.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be accepted from its status.</exception>
    public void Accept(DateTime at)
    {
        ChangeStatus(QuoteStatus.Accepted);
        SignedAt ??= at;
    }

    /// <summary>
    /// Marks the quote as converted into a sales order; the quote ends accepted.
    /// </summary>
    /// <param name="orderId">The sales order.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be accepted from its status.</exception>
    public void MarkConvertedToOrder(Guid orderId)
    {
        ChangeStatus(QuoteStatus.Accepted);
        ConvertedToOrderId = orderId;
    }

    /// <summary>
    /// Moves the quote to "expired".
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The quote cannot expire from its status.</exception>
    public void Expire() => ChangeStatus(QuoteStatus.Expired);

    /// <summary>
    /// Starts the group of revisions of the quote: the group is identified by the first quote.
    /// </summary>
    public void StartGroup() => QuoteGroupUuid ??= Id;

    /// <summary>
    /// Replaces the quote by a newer revision: the quote becomes superseded and is no longer the current revision.
    /// </summary>
    /// <param name="at">The time of the replacement.</param>
    /// <exception cref="BusinessRuleViolationException">The quote cannot be superseded from its status.</exception>
    public void Supersede(DateTime at)
    {
        ChangeStatus(QuoteStatus.Superseded);
        SupersededAt = at;
        IsCurrentRevision = false;
        StartGroup();
    }

    /// <summary>
    /// Builds the next revision: a new draft with the next revision number, a link to this quote and the commercial
    /// attributes of this quote. The lines and the totals are set by the caller.
    /// </summary>
    /// <param name="number">The number of the revision, taken from the quote series.</param>
    /// <param name="date">The document date of the revision.</param>
    /// <returns>The new quote, still without tenant.</returns>
    public Quote CreateRevision(string number, DateOnly date)
    {
        var revision = new Quote(ContactId, number, date, Currency)
        {
            RevisionNumber = RevisionNumber + 1,
            RevisionOfQuoteId = Id,
            QuoteGroupUuid = QuoteGroupUuid ?? Id,
            AllowOptionalSelection = AllowOptionalSelection,
        };
        revision.SetCommercialTerms(PriceListId, DiscountPolicyId, PaymentTerms, ShippingTerms);
        revision.SetValidUntil(ValidUntil);
        revision.SetTexts(Notes, CustomText);
        return revision;
    }

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must have exactly three characters.");
    }
}
