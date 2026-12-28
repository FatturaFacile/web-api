// <copyright file="AccessAttempt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>An authentication event to record.</summary>
/// <param name="EventType">One of <see cref="Domain.Siem.AccessEventTypes"/>.</param>
public sealed record AccessAttempt(string EventType)
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the e-mail that was typed; it is masked before it is stored.</summary>
    public string? Email { get; init; }

    /// <summary>Gets a value indicating whether an administrator acted.</summary>
    public bool IsSysadminAction { get; init; }

    /// <summary>Gets the client kind when it differs from the one of the request.</summary>
    public string? Platform { get; init; }

    /// <summary>Gets the details; they are redacted.</summary>
    public IReadOnlyDictionary<string, object?>? Metadata { get; init; }
}
