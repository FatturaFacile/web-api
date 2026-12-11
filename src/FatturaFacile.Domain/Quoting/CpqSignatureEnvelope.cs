// <copyright file="CpqSignatureEnvelope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// The signature of a proposal by the customer: the signer, the provider and the evidence (table "cpq_signature_envelopes").
/// </summary>
/// <param name="quoteId">The quote revision.</param>
/// <param name="level">The signature level (see <see cref="CpqSignatureLevels"/>).</param>
/// <param name="provider">The provider ("native", a trust service provider).</param>
/// <param name="signerName">The signer.</param>
public sealed class CpqSignatureEnvelope(Guid quoteId, string level, string provider, string signerName) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of an envelope waiting for the signer.</summary>
    public const string Pending = "pending";

    /// <summary>The status of an envelope the signer completed.</summary>
    public const string Completed = "signed";

    /// <summary>The longest browser description that is kept.</summary>
    public const int UserAgentMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the quote revision.</summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>Gets the signature level.</summary>
    public string Level { get; } = CpqSignatureLevels.IsValid(level)
        ? level
        : throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown signature level.");

    /// <summary>Gets the provider.</summary>
    public string Provider { get; } = CatalogText.Required(provider, 32, nameof(provider));

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Pending;

    /// <summary>Gets the signer.</summary>
    public string SignerName { get; } = CatalogText.Required(signerName, 190, nameof(signerName));

    /// <summary>Gets the role of the signer.</summary>
    public string? SignerRole { get; private set; }

    /// <summary>Gets the e-mail address of the signer.</summary>
    public string? SignerEmail { get; private set; }

    /// <summary>Gets the phone number of the signer.</summary>
    public string? SignerPhone { get; private set; }

    /// <summary>Gets the channel the one-time password went through.</summary>
    public string? OtpChannel { get; private set; }

    /// <summary>Gets the hash of the one-time password.</summary>
    public string? OtpHash { get; private set; }

    /// <summary>Gets the end of validity of the one-time password (UTC).</summary>
    public DateTime? OtpExpiresAt { get; private set; }

    /// <summary>Gets the failed attempts with the one-time password.</summary>
    public int OtpAttempts { get; private set; }

    /// <summary>Gets the reference of the provider.</summary>
    public string? ProviderReference { get; private set; }

    /// <summary>Gets the SHA-256 of the signed document.</summary>
    public string? DocumentHash { get; private set; }

    /// <summary>Gets a value indicating whether the signer gave consent.</summary>
    public bool ConsentGiven { get; private set; }

    /// <summary>Gets the address of the signer.</summary>
    public string? SignerIp { get; private set; }

    /// <summary>Gets the browser of the signer.</summary>
    public string? SignerUserAgent { get; private set; }

    /// <summary>Gets the time of the signature (UTC).</summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>Gets the verification data as JSON.</summary>
    public string? VerificationMetadata { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the contact data of the signer.
    /// </summary>
    /// <param name="role">The role.</param>
    /// <param name="email">The e-mail address.</param>
    /// <param name="phone">The phone number.</param>
    public void SetSigner(string? role, string? email, string? phone)
    {
        SignerRole = role;
        SignerEmail = email;
        SignerPhone = phone;
    }

    /// <summary>
    /// Records the one-time password sent to the signer and resets the failed attempts.
    /// </summary>
    /// <param name="channel">The channel it was sent through.</param>
    /// <param name="hash">The hash of the password.</param>
    /// <param name="expiresAt">The end of its validity (UTC).</param>
    public void SetOtp(string channel, string hash, DateTime expiresAt)
    {
        OtpChannel = channel;
        OtpHash = hash;
        OtpExpiresAt = expiresAt;
        OtpAttempts = 0;
    }

    /// <summary>
    /// Counts a failed attempt with the one-time password.
    /// </summary>
    public void RegisterFailedOtpAttempt() => OtpAttempts++;

    /// <summary>
    /// Chooses the channel the one-time code is sent through.
    /// </summary>
    /// <param name="channel">The channel: "email" or "sms".</param>
    public void ChooseOtpChannel(string channel) => OtpChannel = channel;

    /// <summary>
    /// Records the explicit consent of the signer to sign electronically, with the address and the browser it was given from.
    /// </summary>
    /// <param name="ipAddress">The address of the signer.</param>
    /// <param name="userAgent">The browser of the signer; the part beyond 500 characters is dropped.</param>
    public void RecordConsent(string? ipAddress, string? userAgent)
    {
        ConsentGiven = true;
        SignerIp = ipAddress;
        SignerUserAgent = userAgent is { Length: > UserAgentMaxLength } ? userAgent[..UserAgentMaxLength] : userAgent;
    }

    /// <summary>
    /// Burns the one-time code, which can be used once.
    /// </summary>
    public void ConsumeOtp() => OtpHash = null;

    /// <summary>
    /// Records the reference of the provider.
    /// </summary>
    /// <param name="reference">The reference.</param>
    public void SetProviderReference(string? reference) => ProviderReference = reference;

    /// <summary>
    /// Completes the signature.
    /// </summary>
    /// <param name="documentHash">The SHA-256 of the signed document.</param>
    /// <param name="consentGiven">Whether the signer gave consent.</param>
    /// <param name="ipAddress">The address of the signer.</param>
    /// <param name="userAgent">The browser of the signer.</param>
    /// <param name="signedAt">The time of the signature (UTC).</param>
    /// <param name="verificationMetadata">The verification data as JSON.</param>
    public void Sign(string documentHash, bool consentGiven, string? ipAddress, string? userAgent, DateTime signedAt, string? verificationMetadata)
    {
        Status = Completed;
        DocumentHash = documentHash;
        ConsentGiven = consentGiven;
        SignerIp = ipAddress;
        SignerUserAgent = userAgent is { Length: > UserAgentMaxLength } ? userAgent[..UserAgentMaxLength] : userAgent;
        SignedAt = signedAt;
        VerificationMetadata = verificationMetadata;
    }
}
