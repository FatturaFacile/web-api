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
    public string? ChannelType { get; }

    /// <summary>Gets the default recipient code.</summary>
    public string DefaultCodiceDestinatario { get; } = DefaultRecipientCode;

    /// <summary>Gets the certified address.</summary>
    public string? PecAddress { get; }

    /// <summary>Gets the signature mode.</summary>
    public string SignatureMode { get; } = NoSignature;

    /// <summary>Gets the reference of the certificate.</summary>
    public string? CertificateReference { get; }

    /// <summary>Gets a value indicating whether files are signed on send.</summary>
    public bool AutoSignOnSend { get; }

    /// <summary>Gets a value indicating whether the legal archive is on.</summary>
    public bool LegalArchivingEnabled { get; }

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
}
