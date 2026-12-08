// <copyright file="SdiConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// The transmission and signature settings of a company. Credentials and certificates are write-only.
/// </summary>
/// <param name="TransmitterCountryCode">The country of the transmitter.</param>
/// <param name="TransmitterFiscalCode">The fiscal code of the transmitter.</param>
/// <param name="ProgressivoInvioCounter">The last ProgressivoInvio handed out.</param>
/// <param name="ChannelType">The kind of channel.</param>
/// <param name="DefaultCodiceDestinatario">The default recipient code.</param>
/// <param name="PecAddress">The certified address.</param>
/// <param name="CertificateReference">The reference of the certificate.</param>
/// <param name="AutoSignOnSend">Whether files are signed on send.</param>
/// <param name="LegalArchivingEnabled">Whether the legal archive is on.</param>
/// <param name="SandboxSimulatorEnabled">Whether receipts may be simulated.</param>
/// <param name="SignatureMode">The signature mode.</param>
/// <param name="HasCredentials">Whether credentials are stored.</param>
/// <param name="HasCertificate">Whether a certificate is stored.</param>
public sealed record SdiConfigurationDto(
    string TransmitterCountryCode,
    string? TransmitterFiscalCode,
    int ProgressivoInvioCounter,
    string? ChannelType,
    string DefaultCodiceDestinatario,
    string? PecAddress,
    string? CertificateReference,
    bool AutoSignOnSend,
    bool LegalArchivingEnabled,
    bool SandboxSimulatorEnabled,
    string SignatureMode,
    bool HasCredentials,
    bool HasCertificate);
