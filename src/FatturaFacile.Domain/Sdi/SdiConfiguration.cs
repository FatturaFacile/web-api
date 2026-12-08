// <copyright file="SdiConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The SDI configuration of a tenant ("sdi_configurations"), at most one per tenant.
/// </summary>
public sealed class SdiConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default transmitter country and recipient code.</summary>
    public const string DefaultCountry = "IT";

    /// <summary>The recipient code used when the recipient states none.</summary>
    public const string DefaultRecipientCode = "0000000";

    /// <summary>The signature mode of a tenant that does not sign.</summary>
    public const string NoSignature = "none";

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the country of the transmitter.</summary>
    public string TransmitterCountryCode { get; private set; } = DefaultCountry;

    /// <summary>Gets the fiscal code of the transmitter.</summary>
    public string? TransmitterFiscalCode { get; private set; }

    /// <summary>Gets the last ProgressivoInvio handed out.</summary>
    public int ProgressivoInvioCounter { get; }

    /// <summary>Gets the channel.</summary>
    public string? ChannelType { get; private set; }

    /// <summary>Gets the default recipient code.</summary>
    public string DefaultCodiceDestinatario { get; private set; } = DefaultRecipientCode;

    /// <summary>Gets the certified address.</summary>
    public string? PecAddress { get; private set; }

    /// <summary>Gets the signature mode, one of <see cref="SdiSignatureModes.All"/>.</summary>
    public string SignatureMode { get; private set; } = NoSignature;

    /// <summary>Gets the reference of the certificate.</summary>
    public string? CertificateReference { get; private set; }

    /// <summary>Gets a value indicating whether files are signed on send.</summary>
    public bool AutoSignOnSend { get; private set; }

    /// <summary>Gets a value indicating whether the legal archive is on.</summary>
    public bool LegalArchivingEnabled { get; private set; }

    /// <summary>Gets the encrypted credentials of the signature or transmission service (write-only).</summary>
    public string? EncryptedCredentials { get; }

    /// <summary>Gets the encrypted PKCS#12 certificate and its password (write-only).</summary>
    public string? EncryptedCertificate { get; private set; }

    /// <summary>Gets a value indicating whether receipts may be simulated.</summary>
    public bool SandboxSimulatorEnabled { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the transmitter identity used in the file names of resubmissions.
    /// </summary>
    /// <param name="countryCode">The country, Italy when empty.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    public void SetTransmitter(string? countryCode, string? fiscalCode)
    {
        TransmitterCountryCode = string.IsNullOrWhiteSpace(countryCode) ? DefaultCountry : countryCode.Trim().ToUpperInvariant();
        TransmitterFiscalCode = string.IsNullOrWhiteSpace(fiscalCode) ? null : fiscalCode.Trim();
    }

    /// <summary>
    /// Turns the receipt simulator on or off.
    /// </summary>
    /// <param name="enabled">Whether receipts may be simulated.</param>
    public void EnableSandboxSimulator(bool enabled) => SandboxSimulatorEnabled = enabled;

    /// <summary>
    /// Sets how files are addressed.
    /// </summary>
    /// <param name="channelType">The kind of channel, if stated.</param>
    /// <param name="recipientCode">The default recipient code.</param>
    /// <param name="pecAddress">The certified address.</param>
    public void SetRouting(string? channelType, string recipientCode, string? pecAddress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipientCode);
        ChannelType = channelType;
        DefaultCodiceDestinatario = recipientCode;
        PecAddress = pecAddress;
    }

    /// <summary>
    /// Sets how files are signed and archived.
    /// </summary>
    /// <param name="signatureMode">One of <see cref="SdiSignatureModes.All"/>.</param>
    /// <param name="certificateReference">The reference of the certificate.</param>
    /// <param name="autoSignOnSend">Whether files are signed on send.</param>
    /// <param name="legalArchivingEnabled">Whether the legal archive is on.</param>
    public void SetSignature(string signatureMode, string? certificateReference, bool autoSignOnSend, bool legalArchivingEnabled)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(signatureMode);
        SignatureMode = signatureMode;
        CertificateReference = certificateReference;
        AutoSignOnSend = autoSignOnSend;
        LegalArchivingEnabled = legalArchivingEnabled;
    }

    /// <summary>
    /// Replaces the stored certificate.
    /// </summary>
    /// <param name="encryptedCertificate">The certificate, already encrypted.</param>
    public void StoreCertificate(string encryptedCertificate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(encryptedCertificate);
        EncryptedCertificate = encryptedCertificate;
    }
}
