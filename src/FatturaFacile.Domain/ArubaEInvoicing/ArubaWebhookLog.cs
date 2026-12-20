// <copyright file="ArubaWebhookLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A call of the webhook of Aruba, kept to recognise a repeated call and to find out what went wrong.</summary>
public sealed class ArubaWebhookLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the endpoint that was called, see <see cref="ArubaWebhookEndpoints"/>.</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>Gets or sets the fingerprint of the call: the same call has the same key.</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the user name Aruba sent.</summary>
    public string? ArubaUsername { get; set; }

    /// <summary>Gets or sets the headers of the call that are safe to keep (no credentials).</summary>
    public IReadOnlyDictionary<string, string?> Headers { get; set; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets or sets the body of the call.</summary>
    public string? Payload { get; set; }

    /// <summary>Gets or sets the address the call came from.</summary>
    public string? SourceIp { get; set; }

    /// <summary>Gets or sets a value indicating whether the secret of the call was the right one.</summary>
    public bool SignatureValid { get; set; }

    /// <summary>Gets or sets the state, see <see cref="ArubaWebhookStates"/>.</summary>
    public string State { get; set; } = ArubaWebhookStates.Received;

    /// <summary>Gets or sets why the call could not be processed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets when the call was processed.</summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
