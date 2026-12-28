// <copyright file="BranchContextBranchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A branch of the selector of the header.</summary>
public sealed record BranchContextBranchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string BranchCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the branch type code.</summary>
    public string BranchType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the branch is the headquarters.</summary>
    public bool IsHeadquarters { get; init; }

    /// <summary>Gets the country.</summary>
    public string AddressCountry { get; init; } = string.Empty;
}
