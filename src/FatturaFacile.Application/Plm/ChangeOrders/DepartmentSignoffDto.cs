// <copyright file="DepartmentSignoffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The sign-off of one department.</summary>
public sealed record DepartmentSignoffDto
{
    /// <summary>Gets the department.</summary>
    public string Department { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the actor.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the declared role.</summary>
    public string? ActorRole { get; init; }

    /// <summary>Gets the decision time.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the fingerprint.</summary>
    public string? SignOffHash { get; init; }
}
