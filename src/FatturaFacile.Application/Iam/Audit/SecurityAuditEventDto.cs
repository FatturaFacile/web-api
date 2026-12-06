// <copyright file="SecurityAuditEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// An entry of the security audit trail as the API shows it.
/// </summary>
public sealed record SecurityAuditEventDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the instant of the event.
    /// </summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; init; }

    /// <summary>
    /// Gets the user the event is about.
    /// </summary>
    public Guid? UserId { get; init; }

    /// <summary>
    /// Gets the user that performed the action.
    /// </summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>
    /// Gets the display data of the user the event is about.
    /// </summary>
    public AuditUser? User { get; init; }

    /// <summary>
    /// Gets the event type.
    /// </summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the category of the event type.
    /// </summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>
    /// Gets the translation key of the event type.
    /// </summary>
    public string TranslationKey { get; init; } = string.Empty;

    /// <summary>
    /// Gets the outcome, "success" or "failure".
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; init; }

    /// <summary>
    /// Gets the user agent.
    /// </summary>
    public string? UserAgent { get; init; }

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

    /// <summary>
    /// The display data of a user.
    /// </summary>
    /// <param name="Id">The user identifier.</param>
    /// <param name="Name">The display name.</param>
    /// <param name="Email">The e-mail address.</param>
    public sealed record AuditUser(Guid Id, string Name, string Email);
}
