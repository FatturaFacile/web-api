// <copyright file="WebhookAttemptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>One attempt of a delivery.</summary>
public sealed record WebhookAttemptDto
{
    /// <summary>Gets the number.</summary>
    public int AttemptNumber { get; init; }

    /// <summary>Gets a value indicating whether it succeeded.</summary>
    public bool Succeeded { get; init; }

    /// <summary>Gets the status code.</summary>
    public int? ResponseCode { get; init; }

    /// <summary>Gets the duration.</summary>
    public int DurationMs { get; init; }

    /// <summary>Gets the error.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the start of the answer.</summary>
    public string? ResponseExcerpt { get; init; }

    /// <summary>Gets the moment.</summary>
    public DateTime? CreatedAt { get; init; }
}
