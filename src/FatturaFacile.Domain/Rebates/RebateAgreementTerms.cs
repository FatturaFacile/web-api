// <copyright file="RebateAgreementTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The terms a rebate agreement is created or redefined with while it is a draft.
/// </summary>
public sealed record RebateAgreementTerms
{
    /// <summary>Gets who owes the rebate, see <see cref="RebateDirections"/>.</summary>
    public string Direction { get; init; } = RebateDirections.Sales;

    /// <summary>Gets the customer or supplier.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets how the scale of tiers is applied, see <see cref="RebateTierModes"/>.</summary>
    public string TierMode { get; init; } = RebateTierModes.Retroactive;

    /// <summary>Gets the first day of the agreement.</summary>
    public DateOnly StartsOn { get; init; }

    /// <summary>Gets the last day of the agreement.</summary>
    public DateOnly EndsOn { get; init; }

    /// <summary>Gets the currency (three characters).</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the kind of programme, see <see cref="RebateTypes"/>.</summary>
    public string RebateType { get; init; } = RebateTypes.TieredVolume;

    /// <summary>Gets the supplier blanket contract the programme belongs to.</summary>
    public Guid? SupplierContractId { get; init; }

    /// <summary>Gets the spend that unlocks the fixed bonus.</summary>
    public decimal? FixedBonusTarget { get; init; }

    /// <summary>Gets the fixed bonus.</summary>
    public decimal? FixedBonusAmount { get; init; }

    /// <summary>Gets how often the rebate is accrued, see <see cref="RebateAccrualFrequencies"/>.</summary>
    public string AccrualFrequency { get; init; } = RebateAccrualFrequencies.Monthly;

    /// <summary>Gets the ledger account of the accrual.</summary>
    public Guid? AccrualAccountId { get; init; }

    /// <summary>Gets the ledger account of the income.</summary>
    public Guid? IncomeAccountId { get; init; }
}
