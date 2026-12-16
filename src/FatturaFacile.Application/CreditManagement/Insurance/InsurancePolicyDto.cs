// <copyright file="InsurancePolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>A credit insurance policy with what has been granted under it.</summary>
public sealed record InsurancePolicyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the insurer.</summary>
    public string Insurer { get; init; } = string.Empty;

    /// <summary>Gets the policy number.</summary>
    public string PolicyNumber { get; init; } = string.Empty;

    /// <summary>Gets the first day of the policy.</summary>
    public DateOnly StartsOn { get; init; }

    /// <summary>Gets the last day of the policy.</summary>
    public DateOnly EndsOn { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the percentage of a loss the insurer pays.</summary>
    public decimal CoveragePercentage { get; init; }

    /// <summary>Gets the most the covers granted under the policy can add up to.</summary>
    public decimal? MaxTotalCover { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the sum of the covers granted under the policy.</summary>
    public decimal GrantedTotal { get; init; }

    /// <summary>Gets a value indicating whether the policy is in force today.</summary>
    public bool IsInForce { get; init; }
}
