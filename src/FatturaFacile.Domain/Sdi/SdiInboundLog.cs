// <copyright file="SdiInboundLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// A message read from an SDI channel ("ei_inbound_logs"). A quarantined message keeps its whole original content.
/// </summary>
public sealed class SdiInboundLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SdiInboundLog"/> class.
    /// </summary>
    /// <param name="provider">The channel that delivered the message.</param>
    /// <param name="eventType">The kind of event.</param>
    /// <param name="fingerprint">The unique fingerprint that makes a delivery idempotent.</param>
    /// <param name="status">One of <see cref="SdiInboundStatuses"/>.</param>
    public SdiInboundLog(string provider, string eventType, string fingerprint, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(fingerprint);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Provider = provider;
        EventType = eventType;
        Fingerprint = fingerprint;
        Status = status;
    }

    private SdiInboundLog()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the invoice the message concerns.</summary>
    public Guid? InvoiceId { get; }

    /// <summary>Gets the channel that delivered the message.</summary>
    public string Provider { get; } = string.Empty;

    /// <summary>Gets the kind of event.</summary>
    public string EventType { get; } = string.Empty;

    /// <summary>Gets the identifier of the transmission.</summary>
    public string? SdiUuid { get; }

    /// <summary>Gets the unique fingerprint of the delivery.</summary>
    public string Fingerprint { get; } = string.Empty;

    /// <summary>Gets what is known about the message.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Payload { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; } = SdiInboundStatuses.Received;

    /// <summary>Gets why the message was refused.</summary>
    public string? Error { get; private set; }

    /// <summary>Gets when the message was processed.</summary>
    public DateTime? ProcessedAt { get; }

    /// <summary>Gets where the message came from.</summary>
    public string? SourceReference { get; private set; }

    /// <summary>Gets the base64 of the original message.</summary>
    public string? RawContent { get; private set; }

    /// <summary>Gets whether the signature of the message verified, when it had one.</summary>
    public bool? SignatureVerified { get; private set; }

    /// <summary>Gets how many times the message was read again.</summary>
    public int Attempts { get; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Keeps the original message aside with the reasons of the refusal.
    /// </summary>
    /// <param name="sourceReference">Where the message came from.</param>
    /// <param name="rawContent">The base64 of the message.</param>
    /// <param name="error">The reasons.</param>
    /// <param name="signatureVerified">Whether the signature verified.</param>
    /// <param name="payload">What is known about the message.</param>
    public void KeepOriginal(string? sourceReference, string? rawContent, string? error, bool? signatureVerified, IReadOnlyDictionary<string, JsonElement>? payload)
    {
        SourceReference = sourceReference;
        RawContent = rawContent;
        Error = error;
        SignatureVerified = signatureVerified;
        Payload = payload;
    }
}
