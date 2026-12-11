// <copyright file="CpqQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// One revision of an interactive quote (table "cpq_quotes"): the commercial proposal with its sections, lines, margin
/// guardrail, public link and conversion. A revision is immutable once it leaves draft and pending approval.
/// </summary>
/// <param name="quoteNumber">The quote number ("OFF-2026-00001.01").</param>
/// <param name="numberPrefix">The prefix of the number.</param>
/// <param name="numberYear">The year of the number.</param>
/// <param name="numberSequence">The sequence of the number inside the year.</param>
public sealed class CpqQuote(string quoteNumber, string numberPrefix, int numberYear, int numberSequence) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the quote number.</summary>
    public const int QuoteNumberMaxLength = 40;

    /// <summary>The code of an edit of a frozen revision.</summary>
    public const string ImmutableCode = "quote_revision_immutable";

    /// <summary>The maximum length of the customer name and e-mail.</summary>
    public const int CustomerMaxLength = 190;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the first revision of the quote this revision belongs to.</summary>
    public Guid? RootQuoteId { get; private set; }

    /// <summary>Gets the revision this one was cloned from.</summary>
    public Guid? ParentQuoteId { get; private set; }

    /// <summary>Gets the quote number.</summary>
    public string QuoteNumber { get; } = CatalogText.Required(quoteNumber, QuoteNumberMaxLength, nameof(quoteNumber));

    /// <summary>Gets the prefix of the number.</summary>
    public string NumberPrefix { get; } = CatalogText.Required(numberPrefix, 12, nameof(numberPrefix));

    /// <summary>Gets the year of the number.</summary>
    public int NumberYear { get; } = numberYear;

    /// <summary>Gets the sequence of the number.</summary>
    public int NumberSequence { get; } = numberSequence;

    /// <summary>Gets the revision number, starting at 1.</summary>
    public int Revision { get; private set; } = 1;

    /// <summary>Gets the status (see <see cref="CpqQuoteStatuses"/>).</summary>
    public string Status { get; private set; } = CpqQuoteStatuses.Draft;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; private set; } = "IT";

    /// <summary>Gets the locale.</summary>
    public string Locale { get; private set; } = "it-IT";

    /// <summary>Gets the customer record.</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the sales representative.</summary>
    public Guid? SalesRepId { get; private set; }

    /// <summary>Gets the customer name.</summary>
    public string? CustomerName { get; private set; }

    /// <summary>Gets the customer e-mail address.</summary>
    public string? CustomerEmail { get; private set; }

    /// <summary>Gets the customer phone number.</summary>
    public string? CustomerPhone { get; private set; }

    /// <summary>Gets the billing address as JSON.</summary>
    public string? BillingAddress { get; private set; }

    /// <summary>Gets the shipping address as JSON.</summary>
    public string? ShippingAddress { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>Gets the exchange rate.</summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidUntil { get; private set; }

    /// <summary>Gets the payment terms.</summary>
    public string? PaymentTerms { get; private set; }

    /// <summary>Gets the incoterms.</summary>
    public string? Incoterms { get; private set; }

    /// <summary>Gets the cover letter.</summary>
    public string? CoverLetter { get; private set; }

    /// <summary>Gets the terms and conditions.</summary>
    public string? TermsAndConditions { get; private set; }

    /// <summary>Gets the discount applied to the whole quote, in percent.</summary>
    public decimal HeaderDiscountPercent { get; private set; }

    /// <summary>Gets the minimum margin of the quote in percent, below which it needs approval.</summary>
    public decimal? MinMarginPercent { get; private set; }

    /// <summary>Gets a value indicating whether the margin is below the minimum.</summary>
    public bool RequiresApproval { get; private set; }

    /// <summary>Gets a value indicating whether the accepted proposal converts automatically.</summary>
    public bool AutoConvert { get; private set; }

    /// <summary>Gets the automatic conversion target.</summary>
    public string? AutoConvertTarget { get; private set; }

    /// <summary>Gets the signature level.</summary>
    public string SignatureLevel { get; private set; } = CpqSignatureLevels.SesOtp;

    /// <summary>Gets the net total.</summary>
    public decimal TotalNet { get; private set; }

    /// <summary>Gets the tax total.</summary>
    public decimal TotalTax { get; private set; }

    /// <summary>Gets the payable total.</summary>
    public decimal TotalGross { get; private set; }

    /// <summary>Gets the cost total.</summary>
    public decimal TotalCost { get; private set; }

    /// <summary>Gets the margin in percent of the net total.</summary>
    public decimal? MarginPercent { get; private set; }

    /// <summary>Gets the frozen snapshot of the proposal as JSON.</summary>
    public string? FrozenSnapshot { get; private set; }

    /// <summary>Gets the SHA-256 of the frozen snapshot.</summary>
    public string? SnapshotHash { get; private set; }

    /// <summary>Gets the SHA-256 of the public link token.</summary>
    public string? PublicTokenHash { get; private set; }

    /// <summary>Gets the hash of the PIN of the public link.</summary>
    public string? PublicPinHash { get; private set; }

    /// <summary>Gets the end of validity of the public link (UTC).</summary>
    public DateTime? PublicExpiresAt { get; private set; }

    /// <summary>Gets the time the revision was sent (UTC).</summary>
    public DateTime? IssuedAt { get; private set; }

    /// <summary>Gets the time the customer opened the proposal (UTC).</summary>
    public DateTime? ViewedAt { get; private set; }

    /// <summary>Gets the time the customer accepted (UTC).</summary>
    public DateTime? AcceptedAt { get; private set; }

    /// <summary>Gets the time the customer rejected (UTC).</summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>Gets the reason of the rejection.</summary>
    public string? RejectionReason { get; private set; }

    /// <summary>Gets the selections of the customer as a JSON object.</summary>
    public string? CustomerSelections { get; private set; }

    /// <summary>Gets the storage path of the signed proposal.</summary>
    public string? SignedDocumentPath { get; private set; }

    /// <summary>Gets the SHA-256 of the signed proposal.</summary>
    public string? SignedDocumentHash { get; private set; }

    /// <summary>Gets the storage path of the audit certificate.</summary>
    public string? AuditCertificatePath { get; private set; }

    /// <summary>Gets the SHA-256 of the audit certificate.</summary>
    public string? AuditCertificateHash { get; private set; }

    /// <summary>Gets the sales order the quote was converted into.</summary>
    public Guid? ConvertedSalesOrderId { get; private set; }

    /// <summary>Gets the invoice the quote was converted into.</summary>
    public Guid? ConvertedInvoiceId { get; private set; }

    /// <summary>Gets a value indicating whether the revision is frozen.</summary>
    public bool IsFrozen => CpqQuoteStatuses.IsFrozen(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Makes the revision the first of its chain.
    /// </summary>
    public void StartChain() => RootQuoteId = Id;

    /// <summary>
    /// Makes the revision a new draft of an existing chain.
    /// </summary>
    /// <param name="rootQuoteId">The first revision of the quote.</param>
    /// <param name="parentQuoteId">The revision it is cloned from.</param>
    /// <param name="revision">The revision number.</param>
    public void StartRevision(Guid rootQuoteId, Guid parentQuoteId, int revision)
    {
        RootQuoteId = rootQuoteId;
        ParentQuoteId = parentQuoteId;
        Revision = revision;
    }

    /// <summary>
    /// Records that the customer opened the proposal.
    /// </summary>
    /// <param name="viewedAt">The time (UTC).</param>
    public void MarkViewed(DateTime viewedAt)
    {
        ViewedAt ??= viewedAt;
        if (string.Equals(Status, CpqQuoteStatuses.Sent, StringComparison.Ordinal))
        {
            Status = CpqQuoteStatuses.Viewed;
        }
    }

    /// <summary>
    /// Records the rejection of the customer.
    /// </summary>
    /// <param name="rejectedAt">The time (UTC).</param>
    /// <param name="reason">The reason, when given.</param>
    public void Reject(DateTime rejectedAt, string? reason)
    {
        Status = CpqQuoteStatuses.Rejected;
        RejectedAt = rejectedAt;
        RejectionReason = reason;
        PublicTokenHash = null;
    }

    /// <summary>
    /// Refuses an edit of a frozen revision.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The revision is frozen.</exception>
    public void AssertEditable()
    {
        if (IsFrozen)
        {
            throw new BusinessRuleViolationException(ImmutableCode, $"Quote {QuoteNumber} is frozen: create a new revision to change it.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["quote_number"] = QuoteNumber });
        }
    }

    /// <summary>
    /// Gets the editable header fields as a value that can be changed with <see langword="with"/>.
    /// </summary>
    /// <returns>The header.</returns>
    public CpqQuoteHeader ToHeader() => new()
    {
        Jurisdiction = Jurisdiction,
        Locale = Locale,
        ContactId = ContactId,
        SalesRepId = SalesRepId,
        CustomerName = CustomerName,
        CustomerEmail = CustomerEmail,
        CustomerPhone = CustomerPhone,
        BillingAddress = BillingAddress,
        ShippingAddress = ShippingAddress,
        Currency = Currency,
        ExchangeRate = ExchangeRate,
        ValidUntil = ValidUntil,
        PaymentTerms = PaymentTerms,
        Incoterms = Incoterms,
        CoverLetter = CoverLetter,
        TermsAndConditions = TermsAndConditions,
        HeaderDiscountPercent = HeaderDiscountPercent,
        MinMarginPercent = MinMarginPercent,
        AutoConvert = AutoConvert,
        AutoConvertTarget = AutoConvertTarget,
        SignatureLevel = SignatureLevel,
    };

    /// <summary>
    /// Replaces the editable header of a draft.
    /// </summary>
    /// <param name="header">The header.</param>
    /// <exception cref="BusinessRuleViolationException">The revision is frozen.</exception>
    public void SetHeader(CpqQuoteHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        AssertEditable();
        Jurisdiction = header.Jurisdiction;
        Locale = header.Locale;
        ContactId = header.ContactId;
        SalesRepId = header.SalesRepId;
        CustomerName = CatalogText.Optional(header.CustomerName, CustomerMaxLength, nameof(header));
        CustomerEmail = CatalogText.Optional(header.CustomerEmail, CustomerMaxLength, nameof(header));
        CustomerPhone = CatalogText.Optional(header.CustomerPhone, 40, nameof(header));
        BillingAddress = header.BillingAddress;
        ShippingAddress = header.ShippingAddress;
        Currency = header.Currency;
        ExchangeRate = header.ExchangeRate;
        ValidUntil = header.ValidUntil;
        PaymentTerms = CatalogText.Optional(header.PaymentTerms, 120, nameof(header));
        Incoterms = CatalogText.Optional(header.Incoterms, 12, nameof(header));
        CoverLetter = header.CoverLetter;
        TermsAndConditions = header.TermsAndConditions;
        HeaderDiscountPercent = header.HeaderDiscountPercent;
        MinMarginPercent = header.MinMarginPercent;
        AutoConvert = header.AutoConvert;
        AutoConvertTarget = header.AutoConvertTarget;
        SignatureLevel = header.SignatureLevel;
    }

    /// <summary>
    /// Stores the totals computed from the lines.
    /// </summary>
    /// <param name="net">The net total.</param>
    /// <param name="tax">The tax total.</param>
    /// <param name="payable">The payable total.</param>
    /// <param name="cost">The cost total.</param>
    /// <param name="marginPercent">The margin in percent of the net total, or <see langword="null"/> without net.</param>
    public void SetTotals(decimal net, decimal tax, decimal payable, decimal cost, decimal? marginPercent)
    {
        TotalNet = net;
        TotalTax = tax;
        TotalGross = payable;
        TotalCost = cost;
        MarginPercent = marginPercent;
        RequiresApproval = MinMarginPercent is { } threshold && marginPercent is { } margin && margin < threshold;
    }

    /// <summary>
    /// Parks the revision until a manager approves its margin.
    /// </summary>
    public void RequestApproval()
    {
        AssertEditable();
        Status = CpqQuoteStatuses.PendingApproval;
        RequiresApproval = true;
    }

    /// <summary>
    /// Freezes and sends the revision.
    /// </summary>
    /// <param name="snapshot">The frozen snapshot as JSON.</param>
    /// <param name="snapshotHash">The SHA-256 of the snapshot.</param>
    /// <param name="validUntil">The last day of validity.</param>
    /// <param name="tokenHash">The SHA-256 of the public link token.</param>
    /// <param name="pinHash">The hash of the PIN, or <see langword="null"/> without PIN.</param>
    /// <param name="expiresAt">The end of validity of the public link (UTC).</param>
    /// <param name="issuedAt">The sending time (UTC).</param>
    public void Issue(string snapshot, string snapshotHash, DateOnly validUntil, string tokenHash, string? pinHash, DateTime expiresAt, DateTime issuedAt)
    {
        AssertEditable();
        FrozenSnapshot = snapshot;
        SnapshotHash = snapshotHash;
        ValidUntil = validUntil;
        PublicTokenHash = tokenHash;
        PublicPinHash = pinHash;
        PublicExpiresAt = expiresAt;
        IssuedAt = issuedAt;
        RequiresApproval = false;
        Status = CpqQuoteStatuses.Sent;
    }

    /// <summary>
    /// Replaces a sent revision by a newer one: it stops being offered and loses its link.
    /// </summary>
    public void Supersede()
    {
        Status = CpqQuoteStatuses.Superseded;
        PublicTokenHash = null;
        PublicPinHash = null;
    }

    /// <summary>
    /// Records the choices of the customer on the optional lines: the quote is being negotiated and its totals follow the choices.
    /// </summary>
    /// <param name="customerSelections">The selections as a JSON object of booleans by line.</param>
    /// <param name="net">The net total of the chosen lines.</param>
    /// <param name="tax">The tax of the chosen lines.</param>
    /// <param name="payable">The payable total of the chosen lines.</param>
    public void Negotiate(string customerSelections, decimal net, decimal tax, decimal payable)
    {
        CustomerSelections = customerSelections;
        ApplyCustomerTotals(net, tax, payable);
        Status = CpqQuoteStatuses.Negotiating;
    }

    /// <summary>
    /// Sets the totals the customer sees, which follow the choices on the optional lines; the cost and the margin stay.
    /// </summary>
    /// <param name="net">The net total.</param>
    /// <param name="tax">The tax.</param>
    /// <param name="payable">The payable total.</param>
    public void ApplyCustomerTotals(decimal net, decimal tax, decimal payable)
    {
        TotalNet = net;
        TotalTax = tax;
        TotalGross = payable;
    }

    /// <summary>
    /// Records the acceptance of the customer.
    /// </summary>
    /// <param name="acceptedAt">The time of the acceptance (UTC).</param>
    /// <param name="customerSelections">The selections of the customer as a JSON object of booleans by line, or <see langword="null"/>.</param>
    public void Accept(DateTime acceptedAt, string? customerSelections)
    {
        Status = CpqQuoteStatuses.Accepted;
        AcceptedAt = acceptedAt;
        CustomerSelections = customerSelections;
    }

    /// <summary>
    /// Records the signed proposal.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="hash">The SHA-256 of the document.</param>
    public void StoreSignedDocument(string path, string hash)
    {
        SignedDocumentPath = CatalogText.Required(path, 255, nameof(path));
        SignedDocumentHash = hash;
    }

    /// <summary>
    /// Records the audit certificate.
    /// </summary>
    /// <param name="path">The storage path.</param>
    /// <param name="hash">The SHA-256 of the document.</param>
    public void StoreAuditCertificate(string path, string hash)
    {
        AuditCertificatePath = CatalogText.Required(path, 255, nameof(path));
        AuditCertificateHash = hash;
    }

    /// <summary>
    /// Records the sales order the quote was converted into.
    /// </summary>
    /// <param name="salesOrderId">The sales order.</param>
    public void MarkConvertedToOrder(Guid salesOrderId)
    {
        ConvertedSalesOrderId = salesOrderId;
        Status = CpqQuoteStatuses.Converted;
    }

    /// <summary>
    /// Records the invoice the quote was converted into.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    public void MarkConvertedToInvoice(Guid invoiceId)
    {
        ConvertedInvoiceId = invoiceId;
        Status = CpqQuoteStatuses.Converted;
    }
}
