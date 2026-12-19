// <copyright file="SignatureRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>A person who signs, approves, witnesses or receives a copy of a signature envelope.</summary>
public sealed class SignatureRecipient : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the envelope.</summary>
    public Guid EnvelopeId { get; set; }

    /// <summary>Gets or sets the turn to sign (1 for every recipient of a parallel envelope).</summary>
    public int SigningOrder { get; set; } = 1;

    /// <summary>Gets or sets the role, see <see cref="SignatureRecipientRoles"/>.</summary>
    public string Role { get; set; } = SignatureRecipientRoles.Signer;

    /// <summary>Gets or sets the full name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the e-mail address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the mobile number in international format.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the protected JSON of the identity data (fiscal code, AHV number, identity document).</summary>
    public string? IdentityMetadataProtected { get; set; }

    /// <summary>Gets or sets the identity check, see <see cref="SignatureAuthMethods"/>.</summary>
    public string AuthMethod { get; set; } = SignatureAuthMethods.EmailLink;

    /// <summary>Gets or sets the JSON of the box where the signature is drawn on the page.</summary>
    public string? SignatureBoxJson { get; set; }

    /// <summary>Gets or sets the status, see <see cref="SignatureRecipientStatuses"/>.</summary>
    public string Status { get; set; } = SignatureRecipientStatuses.Waiting;

    /// <summary>Gets or sets the protected secret of the signing link, kept to send the link again in a reminder.</summary>
    public string? AccessTokenProtected { get; set; }

    /// <summary>Gets or sets the SHA-256 of the secret of the signing link; the secret itself is never stored in the clear.</summary>
    public string? AccessTokenHash { get; set; }

    /// <summary>Gets or sets when the link expires.</summary>
    public DateTime? TokenExpiresAt { get; set; }

    /// <summary>Gets or sets the protected one-time code, bound to the recipient.</summary>
    public string? OtpHash { get; set; }

    /// <summary>Gets or sets when the one-time code expires.</summary>
    public DateTime? OtpExpiresAt { get; set; }

    /// <summary>Gets or sets the wrong codes typed since the code was sent.</summary>
    public int OtpAttempts { get; set; }

    /// <summary>Gets or sets when the recipient was notified.</summary>
    public DateTime? NotifiedAt { get; set; }

    /// <summary>Gets or sets when the recipient opened the document.</summary>
    public DateTime? ViewedAt { get; set; }

    /// <summary>Gets or sets when the recipient gave the consents.</summary>
    public DateTime? ConsentAt { get; set; }

    /// <summary>Gets or sets when the recipient signed.</summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>Gets or sets when the recipient declined.</summary>
    public DateTime? DeclinedAt { get; set; }

    /// <summary>Gets or sets why the recipient declined.</summary>
    public string? DeclineReason { get; set; }

    /// <summary>Gets or sets how the recipient signed (typed, drawn or click, with the engine).</summary>
    public string? SignatureMethod { get; set; }

    /// <summary>Gets or sets the drawn signature (PNG data URI) or the typed name.</summary>
    public string? SignatureData { get; set; }

    /// <summary>Gets or sets the serial of the certificate of the signature.</summary>
    public string? CertificateSerial { get; set; }

    /// <summary>Gets or sets the subject of the certificate of the signature.</summary>
    public string? CertificateSubject { get; set; }

    /// <summary>Gets or sets the identifier of the recipient at the provider.</summary>
    public string? ExternalId { get; set; }

    /// <summary>Gets or sets the sealed biometric evidence of a graphometric signature.</summary>
    public string? BiometricPayload { get; set; }

    /// <summary>Gets or sets the SHA-256 of the document the biometric evidence is bound to.</summary>
    public string? BiometricDocumentSha256 { get; set; }

    /// <summary>Gets or sets when the biometric evidence was captured.</summary>
    public DateTime? BiometricCapturedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
