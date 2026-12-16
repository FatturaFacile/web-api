// <copyright file="LeaseMaturityTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>The figures of a lease or of a currency section.</summary>
public record LeaseMaturityTotalsDto
{
    /// <summary>Gets the payments within one year.</summary>
    public string WithinOneYear { get; init; } = "0.00";

    /// <summary>Gets the payments between one and five years.</summary>
    public string OneToFiveYears { get; init; } = "0.00";

    /// <summary>Gets the payments after five years.</summary>
    public string OverFiveYears { get; init; } = "0.00";

    /// <summary>Gets the undiscounted payments.</summary>
    public string TotalUndiscounted { get; init; } = "0.00";

    /// <summary>Gets the lease liability.</summary>
    public string TotalDiscounted { get; init; } = "0.00";

    /// <summary>Gets the unearned interest.</summary>
    public string UnearnedInterest { get; init; } = "0.00";

    /// <summary>Gets the current part of the liability.</summary>
    public string CurrentLiability { get; init; } = "0.00";

    /// <summary>Gets the non-current part of the liability.</summary>
    public string NonCurrentLiability { get; init; } = "0.00";

    /// <summary>Gets the carrying amount of the right-of-use assets.</summary>
    public string RouCarryingAmount { get; init; } = "0.00";
}
