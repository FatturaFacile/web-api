// <copyright file="SecurityAuditRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// An event to append to the security audit trail.
/// </summary>
public sealed record SecurityAuditRecord
{
    /// <summary>
    /// Gets the event type, one of <see cref="SecurityAuditEvents"/>.
    /// </summary>
    public required string EventType { get; init; }

    /// <summary>
    /// Gets a value indicating whether the action succeeded.
    /// </summary>
    public bool Success { get; init; } = true;

    /// <summary>
    /// Gets the user the event is about.
    /// </summary>
    public Guid? SubjectUserId { get; init; }

    /// <summary>
    /// Gets the tenant of the event; the active tenant when omitted.
    /// </summary>
    public Guid? TenantId { get; init; }

    /// <summary>
    /// Gets the authentication method.
    /// </summary>
    public string? AuthMethod { get; init; }

    /// <summary>
    /// Gets the second factor method.
    /// </summary>
    public string? MfaMethod { get; init; }

    /// <summary>
    /// Gets the reason of a failure.
    /// </summary>
    public string? Reason { get; init; }
}
