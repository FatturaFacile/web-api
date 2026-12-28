// <copyright file="WorkflowDelegationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>A delegation.</summary>
public sealed record WorkflowDelegationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets who is replaced.</summary>
    public Guid DelegatorUserId { get; init; }

    /// <summary>Gets who stands in.</summary>
    public Guid DelegateUserId { get; init; }

    /// <summary>Gets the name of the delegator.</summary>
    public string? DelegatorUserName { get; init; }

    /// <summary>Gets the name of the delegate.</summary>
    public string? DelegateUserName { get; init; }

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the start.</summary>
    public DateTime StartsAt { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTime EndsAt { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the subject types.</summary>
    public IReadOnlyList<string>? DocumentTypes { get; init; }

    /// <summary>Gets the amount cap.</summary>
    public decimal? AmountCap { get; init; }

    /// <summary>Gets a value indicating whether it was not revoked.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets "active" or "expired", after the flag.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
