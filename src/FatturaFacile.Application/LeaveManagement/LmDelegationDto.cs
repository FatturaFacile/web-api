// <copyright file="LmDelegationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>An approval delegation as returned to clients.</summary>
public sealed record LmDelegationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the delegator.</summary>
    public Guid DelegatorUserId { get; init; }

    /// <summary>Gets the delegate.</summary>
    public Guid DelegateUserId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly ValidTo { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the revocation time.</summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>Gets a value indicating whether the delegation applies today.</summary>
    public bool IsActive { get; init; }
}
