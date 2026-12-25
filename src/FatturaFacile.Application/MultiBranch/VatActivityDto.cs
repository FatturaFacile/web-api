// <copyright file="VatActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A separate VAT activity of art. 36 DPR 633/72.</summary>
public sealed record VatActivityDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string ActivityCode { get; init; } = string.Empty;

    /// <summary>Gets the ATECO code.</summary>
    public string? AtecoCode { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string RegimeType { get; init; } = string.Empty;

    /// <summary>Gets the pro-rata percentage of the deduction.</summary>
    public decimal ProRataDeductionPct { get; init; }

    /// <summary>Gets a value indicating whether this is the main activity.</summary>
    public bool IsMainActivity { get; init; }

    /// <summary>Gets a value indicating whether the activity is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when the activity was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
