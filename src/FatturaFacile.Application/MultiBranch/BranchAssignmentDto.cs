// <copyright file="BranchAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The assignment of a user to a branch.</summary>
public sealed record BranchAssignmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the branch, when named.</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the code of the branch.</summary>
    public string? BranchCode { get; init; }

    /// <summary>Gets a value indicating whether the branch is the default of the user.</summary>
    public bool IsDefaultBranch { get; init; }

    /// <summary>Gets a value indicating whether the user sees every branch.</summary>
    public bool CanViewAllBranches { get; init; }
}
