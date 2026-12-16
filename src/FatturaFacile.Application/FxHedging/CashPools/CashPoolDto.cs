// <copyright file="CashPoolDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>A group cash pool structure.</summary>
public sealed record CashPoolDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the holding company of the group.</summary>
    public Guid GroupHoldingCompanyId { get; init; }

    /// <summary>Gets the pool code.</summary>
    public string PoolCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the pool.</summary>
    public string PoolName { get; init; } = string.Empty;

    /// <summary>Gets the currency of the pool.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the master (header) bank account.</summary>
    public Guid HeaderMasterAccountId { get; init; }

    /// <summary>Gets the pooling technique.</summary>
    public string PoolingType { get; init; } = string.Empty;

    /// <summary>Gets the target balance of the participants.</summary>
    public decimal TargetBalanceAmount { get; init; }

    /// <summary>Gets the rule of the lending rate.</summary>
    public RateRuleDto IntercompanyLendingRateRule { get; init; } = new();

    /// <summary>Gets the rule of the borrowing rate.</summary>
    public RateRuleDto IntercompanyBorrowingRateRule { get; init; } = new();

    /// <summary>Gets the day count convention.</summary>
    public string DayCountConvention { get; init; } = string.Empty;

    /// <summary>Gets the liquidation schedule.</summary>
    public JsonElement? QuarterLiquidationSchedule { get; init; }

    /// <summary>Gets what an activation does with a safe harbour breach.</summary>
    public string SafeHarbourEnforcement { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the effective lending rate, in percent.</summary>
    public decimal LendingRate { get; init; }

    /// <summary>Gets the effective borrowing rate, in percent.</summary>
    public decimal BorrowingRate { get; init; }
}
