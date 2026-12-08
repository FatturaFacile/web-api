// <copyright file="EbillSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// One eBill issuer of a company ("ebill_settings"): biller id, provider, protocol, credentials and webhook. The secrets
/// are stored already protected.
/// </summary>
public sealed class EbillSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillSetting"/> class with the defaults of a new issuer.
    /// </summary>
    /// <param name="webhookSlug">The unguessable slug of the webhook address.</param>
    public EbillSetting(string webhookSlug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(webhookSlug);
        WebhookSlug = webhookSlug;
    }

    private EbillSetting()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the label of the issuer.</summary>
    public string? IssuerName { get; private set; }

    /// <summary>Gets a value indicating whether this issuer is used when none is named.</summary>
    public bool IsDefault { get; private set; }

    /// <summary>Gets a value indicating whether eBill is enabled.</summary>
    public bool EbillEnabled { get; private set; }

    /// <summary>Gets the Biller ID.</summary>
    public string? BillerId { get; private set; }

    /// <summary>Gets the provider, one of <see cref="EbillProviders"/>.</summary>
    public string Provider { get; private set; } = EbillProviders.SandboxSimulator;

    /// <summary>Gets the protocol, one of <see cref="EbillProtocols"/>.</summary>
    public string ChannelProtocol { get; private set; } = EbillProtocols.RestJsonXml;

    /// <summary>Gets the address of the gateway.</summary>
    public string? ApiBaseUrl { get; private set; }

    /// <summary>Gets the client identifier.</summary>
    public string? ClientId { get; private set; }

    /// <summary>Gets the protected client secret.</summary>
    public string? ClientSecret { get; private set; }

    /// <summary>Gets the protected signing certificate.</summary>
    public string? SigningCertificatePem { get; private set; }

    /// <summary>Gets the protected private key.</summary>
    public string? PrivateKeyPem { get; private set; }

    /// <summary>Gets the protected webhook secret.</summary>
    public string? WebhookSecret { get; private set; }

    /// <summary>Gets the slug of the webhook address.</summary>
    public string WebhookSlug { get; } = string.Empty;

    /// <summary>Gets how webhook calls are authenticated, one of <see cref="EbillWebhookAuthModes"/>.</summary>
    public string WebhookAuthMode { get; private set; } = EbillWebhookAuthModes.HmacSha256;

    /// <summary>Gets the fingerprint of the pinned client certificate.</summary>
    public string? WebhookMtlsFingerprint { get; private set; }

    /// <summary>Gets a value indicating whether an issued invoice is sent automatically.</summary>
    public bool AutoSendOnInvoiceIssue { get; private set; }

    /// <summary>Gets a value indicating whether a courtesy PDF is attached.</summary>
    public bool AttachCourtesyPdf { get; private set; } = true;

    /// <summary>Gets the invoice format, one of <see cref="EbillDocumentVersions"/>.</summary>
    public string DefaultEbinterfaceVersion { get; private set; } = EbillDocumentVersions.SixEbillXml;

    /// <summary>Gets when the connection was last tested.</summary>
    public DateTime? LastConnectionTestedAt { get; private set; }

    /// <summary>Gets the outcome of the last test, one of <see cref="EbillConnectionStatuses"/>.</summary>
    public string ConnectionStatus { get; private set; } = EbillConnectionStatuses.Untested;

    /// <summary>Gets the latency of the last test, in milliseconds.</summary>
    public int? LastConnectionLatencyMs { get; private set; }

    /// <summary>Gets the message of the last test.</summary>
    public string? LastConnectionMessage { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Makes the issuer the default one, or not.
    /// </summary>
    /// <param name="isDefault">Whether it is the default.</param>
    public void SetDefault(bool isDefault) => IsDefault = isDefault;

    /// <summary>
    /// Sets who invoices.
    /// </summary>
    /// <param name="issuerName">The label.</param>
    /// <param name="billerId">The Biller ID, without separators.</param>
    public void SetIssuer(string? issuerName, string? billerId)
    {
        IssuerName = issuerName;
        BillerId = billerId;
    }

    /// <summary>
    /// Sets how the gateway is reached.
    /// </summary>
    /// <param name="provider">The provider.</param>
    /// <param name="protocol">The protocol.</param>
    /// <param name="apiBaseUrl">The address.</param>
    /// <param name="clientId">The client identifier.</param>
    public void SetChannel(string provider, string protocol, string? apiBaseUrl, string? clientId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(protocol);
        Provider = provider;
        ChannelProtocol = protocol;
        ApiBaseUrl = apiBaseUrl;
        ClientId = clientId;
    }

    /// <summary>
    /// Sets how webhook calls are authenticated.
    /// </summary>
    /// <param name="authMode">The mode.</param>
    /// <param name="mtlsFingerprint">The pinned certificate fingerprint.</param>
    public void SetWebhook(string authMode, string? mtlsFingerprint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authMode);
        WebhookAuthMode = authMode;
        WebhookMtlsFingerprint = mtlsFingerprint;
    }

    /// <summary>
    /// Sets the delivery options.
    /// </summary>
    /// <param name="enabled">Whether eBill is enabled.</param>
    /// <param name="autoSend">Whether issued invoices are sent automatically.</param>
    /// <param name="attachCourtesyPdf">Whether a courtesy PDF is attached.</param>
    /// <param name="version">The invoice format.</param>
    public void SetDelivery(bool enabled, bool autoSend, bool attachCourtesyPdf, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        EbillEnabled = enabled;
        AutoSendOnInvoiceIssue = autoSend;
        AttachCourtesyPdf = attachCourtesyPdf;
        DefaultEbinterfaceVersion = version;
    }

    /// <summary>
    /// Replaces the gateway credentials that are given; a <see langword="null"/> value keeps the stored one.
    /// </summary>
    /// <param name="clientSecret">The protected client secret.</param>
    /// <param name="certificate">The protected certificate.</param>
    /// <param name="privateKey">The protected private key.</param>
    public void StoreCredentials(string? clientSecret, string? certificate, string? privateKey)
    {
        ClientSecret = clientSecret ?? ClientSecret;
        SigningCertificatePem = certificate ?? SigningCertificatePem;
        PrivateKeyPem = privateKey ?? PrivateKeyPem;
    }

    /// <summary>
    /// Replaces the webhook secret.
    /// </summary>
    /// <param name="protectedSecret">The protected secret.</param>
    public void StoreWebhookSecret(string protectedSecret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedSecret);
        WebhookSecret = protectedSecret;
    }

    /// <summary>
    /// Forgets the outcome of the last connection test because the connection settings changed.
    /// </summary>
    public void InvalidateConnectionTest()
    {
        ConnectionStatus = EbillConnectionStatuses.Untested;
        LastConnectionMessage = null;
        LastConnectionLatencyMs = null;
    }

    /// <summary>
    /// Records a connection test.
    /// </summary>
    /// <param name="testedAt">When it ran.</param>
    /// <param name="connected">Whether the gateway was reached and accepted the credentials.</param>
    /// <param name="latencyMs">The latency.</param>
    /// <param name="message">The message of the gateway.</param>
    public void RecordConnectionTest(DateTime testedAt, bool connected, int latencyMs, string? message)
    {
        LastConnectionTestedAt = testedAt;
        ConnectionStatus = connected ? EbillConnectionStatuses.Connected : EbillConnectionStatuses.Failed;
        LastConnectionLatencyMs = latencyMs;
        LastConnectionMessage = message;
    }
}
