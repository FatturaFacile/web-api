// <copyright file="GovSodExceptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>An exception to a segregation of duties rule.</summary>
public sealed record GovSodExceptionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the rule.</summary>
    public Guid RuleId { get; init; }

    /// <summary>Gets the code of the rule; null once the rule is deleted.</summary>
    public string? RuleCode { get; init; }

    /// <summary>Gets the member.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the member with the name.</summary>
    public GovPersonDto? User { get; init; }

    /// <summary>Gets the justification.</summary>
    public string Justification { get; init; } = string.Empty;

    /// <summary>Gets the approver.</summary>
    public Guid ApprovedBy { get; init; }

    /// <summary>Gets the approver with the name.</summary>
    public GovPersonDto? Approver { get; init; }

    /// <summary>Gets the last valid day.</summary>
    public DateOnly ExpiresAt { get; init; }

    /// <summary>Gets the state: "active", "revoked" or "expired".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it was revoked.</summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime CreatedAt { get; init; }
}
