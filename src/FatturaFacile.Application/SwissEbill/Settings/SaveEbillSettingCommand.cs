// <copyright file="SaveEbillSettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Saves an issuer: the default one, the one named by <see cref="IssuerId"/>, or a new one. A field left out keeps the
/// stored value; a secret left empty keeps the stored one.
/// </summary>
public sealed record SaveEbillSettingCommand : ICommand<EbillSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the issuer to change, or <see langword="null"/> for the default one.</summary>
    public Guid? IssuerId { get; init; }

    /// <summary>Gets a value indicating whether a new issuer is added.</summary>
    public bool NewIssuer { get; init; }

    /// <summary>Gets whether eBill is enabled.</summary>
    public Optional<bool?> EbillEnabled { get; init; }

    /// <summary>Gets the label.</summary>
    public Optional<string?> IssuerName { get; init; }

    /// <summary>Gets the Biller ID.</summary>
    public Optional<string?> BillerId { get; init; }

    /// <summary>Gets the provider.</summary>
    public Optional<string?> Provider { get; init; }

    /// <summary>Gets the protocol.</summary>
    public Optional<string?> ChannelProtocol { get; init; }

    /// <summary>Gets the address of the gateway.</summary>
    public Optional<string?> ApiBaseUrl { get; init; }

    /// <summary>Gets the client identifier.</summary>
    public Optional<string?> ClientId { get; init; }

    /// <summary>Gets the client secret in clear.</summary>
    public string? ClientSecret { get; init; }

    /// <summary>Gets the signing certificate in PEM.</summary>
    public string? SigningCertificatePem { get; init; }

    /// <summary>Gets the private key in PEM.</summary>
    public string? PrivateKeyPem { get; init; }

    /// <summary>Gets the webhook secret in clear.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets how webhook calls are authenticated.</summary>
    public Optional<string?> WebhookAuthMode { get; init; }

    /// <summary>Gets the pinned certificate fingerprint.</summary>
    public Optional<string?> WebhookMtlsFingerprint { get; init; }

    /// <summary>Gets whether issued invoices are sent automatically.</summary>
    public Optional<bool?> AutoSendOnInvoiceIssue { get; init; }

    /// <summary>Gets whether a courtesy PDF is attached.</summary>
    public Optional<bool?> AttachCourtesyPdf { get; init; }

    /// <summary>Gets the invoice format.</summary>
    public Optional<string?> DefaultEbinterfaceVersion { get; init; }
}
