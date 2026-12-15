// <copyright file="ScorecardFactorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>A factor of the credit scorecard.</summary>
public sealed record ScorecardFactorDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the source of the sub-score.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the relative weight.</summary>
    public decimal Weight { get; init; }

    /// <summary>Gets a value indicating whether the factor takes part in the scoring.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the calculation order.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
