// <copyright file="UpdateSdiConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Setup;

/// <summary>
/// Saves the SDI configuration of the current tenant. Only the fields sent are changed.
/// </summary>
public sealed record UpdateSdiConfigurationCommand : ICommand<SdiConfigurationDto>, ITransactionalRequest
{
    /// <summary>Gets the country of the transmitter.</summary>
    public Optional<string?> TransmitterCountryCode { get; init; }

    /// <summary>Gets the fiscal code of the transmitter.</summary>
    public Optional<string?> TransmitterFiscalCode { get; init; }

    /// <summary>Gets the kind of channel.</summary>
    public Optional<string?> ChannelType { get; init; }

    /// <summary>Gets the default recipient code.</summary>
    public Optional<string?> DefaultCodiceDestinatario { get; init; }

    /// <summary>Gets the certified address.</summary>
    public Optional<string?> PecAddress { get; init; }

    /// <summary>Gets the signature mode.</summary>
    public Optional<string?> SignatureMode { get; init; }

    /// <summary>Gets the reference of the certificate.</summary>
    public Optional<string?> CertificateReference { get; init; }

    /// <summary>Gets the uploaded PKCS#12 certificate, when one is sent.</summary>
    public ReadOnlyMemory<byte>? Certificate { get; init; }

    /// <summary>Gets the password of the certificate.</summary>
    public string? CertificatePassword { get; init; }

    /// <summary>Gets whether files are signed on send.</summary>
    public Optional<bool?> AutoSignOnSend { get; init; }

    /// <summary>Gets whether the legal archive is on.</summary>
    public Optional<bool?> LegalArchivingEnabled { get; init; }

    /// <summary>Gets whether receipts may be simulated.</summary>
    public Optional<bool?> SandboxSimulatorEnabled { get; init; }
}
