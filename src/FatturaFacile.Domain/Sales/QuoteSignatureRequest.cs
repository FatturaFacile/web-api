// <copyright file="QuoteSignatureRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A tokenized, time-limited link for the customer to review and sign a quote online (Laravel "QuoteSignatureRequest", table
/// "quote_signature_requests"). Only the SHA-256 of the token is stored; once signed the request keeps the audit metadata.
/// </summary>
/// <param name="quoteId">The quote.</param>
/// <param name="tokenHash">The SHA-256 of the token, in hexadecimal.</param>
/// <param name="locale">The language of the link.</param>
/// <param name="expiresAt">The instant the link expires.</param>
public sealed class QuoteSignatureRequest(Guid quoteId, string tokenHash, string locale, DateTime expiresAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the quote.
    /// </summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>
    /// Gets the SHA-256 of the token.
    /// </summary>
    public string TokenHash { get; } = tokenHash;

    /// <summary>
    /// Gets the language of the link.
    /// </summary>
    public string Locale { get; } = locale;

    /// <summary>
    /// Gets the instant the link expires.
    /// </summary>
    public DateTime ExpiresAt { get; } = expiresAt;

    /// <summary>
    /// Gets the instant the link was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Gets the status, one of <see cref="QuoteSignatureStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = QuoteSignatureStatuses.Pending;

    /// <summary>
    /// Gets the name of the signer.
    /// </summary>
    public string? SignerName { get; private set; }

    /// <summary>
    /// Gets the role of the signer.
    /// </summary>
    public string? SignerRole { get; private set; }

    /// <summary>
    /// Gets the purchase order number of the customer.
    /// </summary>
    public string? PurchaseOrderNumber { get; private set; }

    /// <summary>
    /// Gets the signature type, "drawn" or "typed".
    /// </summary>
    public string? SignatureType { get; private set; }

    /// <summary>
    /// Gets the signature, a base64 PNG for a drawn signature or the typed name.
    /// </summary>
    public string? SignatureData { get; private set; }

    /// <summary>
    /// Gets the identifiers of the optional lines the customer took, as a JSON array.
    /// </summary>
    public string? SelectedOptionalItemIds { get; private set; }

    /// <summary>
    /// Gets the changes the customer asked.
    /// </summary>
    public string? ChangeRequest { get; private set; }

    /// <summary>
    /// Gets the IP address of the customer.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the user agent of the customer.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets the SHA-256 of the quote payload as accepted.
    /// </summary>
    public string? PayloadHash { get; private set; }

    /// <summary>
    /// Gets the SHA-256 of the signed PDF.
    /// </summary>
    public string? PdfHash { get; private set; }

    /// <summary>
    /// Gets the instant of the signature.
    /// </summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the link is still waiting for the customer.
    /// </summary>
    public bool IsPending => string.Equals(Status, QuoteSignatureStatuses.Pending, StringComparison.Ordinal);

    /// <summary>
    /// Assigns the owning tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Revokes a link that is still pending; any other link is left as it is.
    /// </summary>
    /// <param name="at">The instant.</param>
    public void Revoke(DateTime at)
    {
        if (!IsPending)
        {
            return;
        }

        Status = QuoteSignatureStatuses.Revoked;
        RevokedAt = at;
    }

    /// <summary>
    /// Records the signature and the audit metadata.
    /// </summary>
    /// <param name="evidence">The signature and its audit metadata.</param>
    /// <param name="at">The instant.</param>
    public void MarkSigned(QuoteSignatureEvidence evidence, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        Status = QuoteSignatureStatuses.SignedOnline;
        SignerName = evidence.SignerName;
        SignerRole = evidence.SignerRole;
        PurchaseOrderNumber = evidence.PurchaseOrderNumber;
        SignatureType = evidence.SignatureType;
        SignatureData = evidence.SignatureData;
        SelectedOptionalItemIds = evidence.SelectedOptionalItemIds;
        IpAddress = evidence.IpAddress;
        UserAgent = evidence.UserAgent;
        PayloadHash = evidence.PayloadHash;
        SignedAt = at;
    }

    /// <summary>
    /// Closes the link because the customer asked changes.
    /// </summary>
    /// <param name="message">The requested changes.</param>
    /// <param name="ipAddress">The IP address of the customer.</param>
    /// <param name="userAgent">The user agent of the customer.</param>
    public void MarkChangesRequested(string message, string? ipAddress, string? userAgent)
    {
        Status = QuoteSignatureStatuses.ChangesRequested;
        ChangeRequest = message;
        IpAddress = ipAddress;
        UserAgent = userAgent;
    }

    /// <summary>
    /// Stores the SHA-256 of the signed PDF.
    /// </summary>
    /// <param name="pdfHash">The hash.</param>
    public void SetPdfHash(string pdfHash) => PdfHash = pdfHash;
}
