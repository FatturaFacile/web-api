// <copyright file="TaxRavvedimentoCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A stored ravvedimento operoso calculation.</summary>
public sealed record TaxRavvedimentoCalculationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the delegation.</summary>
    public Guid? F24Id { get; init; }

    /// <summary>Gets the codice tributo.</summary>
    public string OriginalTaxCode { get; init; } = string.Empty;

    /// <summary>Gets the tax amount.</summary>
    public decimal OriginalTaxAmount { get; init; }

    /// <summary>Gets the original due date.</summary>
    public DateOnly OriginalDueDate { get; init; }

    /// <summary>Gets the late payment date.</summary>
    public DateOnly PlannedLatePaymentDate { get; init; }

    /// <summary>Gets the days of delay.</summary>
    public int DelayDaysCount { get; init; }

    /// <summary>Gets the sanction regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the reduction tier.</summary>
    public string RavvedimentoTier { get; init; } = string.Empty;

    /// <summary>Gets the code of the band.</summary>
    public string TierRuleCode { get; init; } = string.Empty;

    /// <summary>Gets the reduced penalty percentage.</summary>
    public decimal ReducedPenaltyPercentage { get; init; }

    /// <summary>Gets the penalty.</summary>
    public decimal CalculatedPenaltyAmount { get; init; }

    /// <summary>Gets the codice tributo of the penalty.</summary>
    public string PenaltyTaxCode { get; init; } = string.Empty;

    /// <summary>Gets the interest by year.</summary>
    public IReadOnlyList<TaxInterestYearDto> InterestBreakdownByYear { get; init; } = [];

    /// <summary>Gets the interest.</summary>
    public decimal CalculatedInterestAmount { get; init; }

    /// <summary>Gets the codice tributo of the interest.</summary>
    public string? InterestTaxCode { get; init; }

    /// <summary>Gets a value indicating whether the interest is paid with the tax row.</summary>
    public bool InterestAddedToTax { get; init; }
}
