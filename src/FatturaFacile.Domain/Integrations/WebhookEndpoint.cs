// <copyright file="WebhookEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Integrations;

/// <summary>
/// A URL of the tenant that receives the signed events it subscribed to (Laravel "WebhookEndpoint"). The signing secrets
/// are needed to sign, so they are stored protected, never hashed, and are shown only when created or rotated.
/// </summary>
public sealed class WebhookEndpoint : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the https URL.</summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Stored exactly as the user wrote it.")]
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the status (see <see cref="WebhookEndpointStatuses"/>).</summary>
    public string Status { get; set; } = WebhookEndpointStatuses.Active;

    /// <summary>Gets or sets the subscribed events.</summary>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "Mapped by the JSON string list converter.")]
    public List<string> Events { get; set; } = [];

    /// <summary>Gets or sets the payload version the endpoint is pinned to.</summary>
    public string PayloadVersion { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected signing secret.</summary>
    public string ProtectedSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the last characters of the secret.</summary>
    public string SecretHint { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected secret replaced by the last rotation.</summary>
    public string? ProtectedPreviousSecret { get; set; }

    /// <summary>Gets or sets the moment the previous secret stops signing.</summary>
    public DateTime? PreviousSecretExpiresAt { get; set; }

    /// <summary>Gets or sets the failed attempts since the last success.</summary>
    public int ConsecutiveFailures { get; set; }

    /// <summary>Gets or sets when the endpoint was disabled.</summary>
    public DateTime? DisabledAt { get; set; }

    /// <summary>Gets or sets why the endpoint was disabled.</summary>
    public string? DisabledReason { get; set; }

    /// <summary>Gets or sets the last successful delivery.</summary>
    public DateTime? LastSuccessAt { get; set; }

    /// <summary>Gets or sets the last failed attempt.</summary>
    public DateTime? LastFailureAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
