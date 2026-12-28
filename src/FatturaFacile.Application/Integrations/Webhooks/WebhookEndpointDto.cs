// <copyright file="WebhookEndpointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>A webhook endpoint. The secret is filled only by the calls that create or rotate it.</summary>
public sealed record WebhookEndpointDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the URL.</summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as the user wrote it.")]
    public string Url { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the subscribed events.</summary>
    public IReadOnlyList<string> Events { get; init; } = [];

    /// <summary>Gets the payload version.</summary>
    public string PayloadVersion { get; init; } = string.Empty;

    /// <summary>Gets the last characters of the secret.</summary>
    public string SecretHint { get; init; } = string.Empty;

    /// <summary>Gets the signing secret, shown once.</summary>
    public string? Secret { get; init; }

    /// <summary>Gets the moment the previous secret stops signing.</summary>
    public DateTime? PreviousSecretExpiresAt { get; init; }

    /// <summary>Gets the failed attempts since the last success.</summary>
    public int ConsecutiveFailures { get; init; }

    /// <summary>Gets when it was disabled.</summary>
    public DateTime? DisabledAt { get; init; }

    /// <summary>Gets why it was disabled.</summary>
    public string? DisabledReason { get; init; }

    /// <summary>Gets the last success.</summary>
    public DateTime? LastSuccessAt { get; init; }

    /// <summary>Gets the last failure.</summary>
    public DateTime? LastFailureAt { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
