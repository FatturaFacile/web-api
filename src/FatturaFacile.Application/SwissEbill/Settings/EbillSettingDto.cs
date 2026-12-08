// <copyright file="EbillSettingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// An eBill issuer, without its secrets.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="IssuerName">The label.</param>
/// <param name="IsDefault">Whether it is the default issuer.</param>
/// <param name="EbillEnabled">Whether eBill is enabled.</param>
/// <param name="BillerId">The Biller ID.</param>
/// <param name="Provider">The provider.</param>
/// <param name="ChannelProtocol">The protocol.</param>
/// <param name="ApiBaseUrl">The address of the gateway.</param>
/// <param name="ClientId">The client identifier.</param>
/// <param name="HasClientSecret">Whether a client secret is stored.</param>
/// <param name="HasSigningCertificate">Whether a certificate is stored.</param>
/// <param name="HasPrivateKey">Whether a private key is stored.</param>
/// <param name="HasWebhookSecret">Whether a webhook secret is stored.</param>
/// <param name="WebhookAuthMode">How webhook calls are authenticated.</param>
/// <param name="WebhookMtlsFingerprint">The pinned certificate fingerprint.</param>
/// <param name="AutoSendOnInvoiceIssue">Whether issued invoices are sent automatically.</param>
/// <param name="AttachCourtesyPdf">Whether a courtesy PDF is attached.</param>
/// <param name="DefaultEbinterfaceVersion">The invoice format.</param>
/// <param name="LastConnectionTestedAt">When the connection was last tested.</param>
/// <param name="ConnectionStatus">The outcome of the last test.</param>
/// <param name="LastConnectionLatencyMs">The latency of the last test.</param>
/// <param name="LastConnectionMessage">The message of the last test.</param>
/// <param name="WebhookPath">The path of the webhook of the issuer.</param>
public sealed record EbillSettingDto(
    Guid Id,
    string? IssuerName,
    bool IsDefault,
    bool EbillEnabled,
    string? BillerId,
    string Provider,
    string ChannelProtocol,
    string? ApiBaseUrl,
    string? ClientId,
    bool HasClientSecret,
    bool HasSigningCertificate,
    bool HasPrivateKey,
    bool HasWebhookSecret,
    string WebhookAuthMode,
    string? WebhookMtlsFingerprint,
    bool AutoSendOnInvoiceIssue,
    bool AttachCourtesyPdf,
    string DefaultEbinterfaceVersion,
    DateTime? LastConnectionTestedAt,
    string ConnectionStatus,
    int? LastConnectionLatencyMs,
    string? LastConnectionMessage,
    [property: JsonIgnore] string WebhookPath)
{
    /// <summary>
    /// Gets the webhook secret in clear, only right after it was rotated.
    /// </summary>
    public string? WebhookSecret { get; init; }

    /// <summary>
    /// Gets the absolute address of the webhook, set by the host that knows its public address.
    /// </summary>
    public string? WebhookUrl { get; init; }
}
