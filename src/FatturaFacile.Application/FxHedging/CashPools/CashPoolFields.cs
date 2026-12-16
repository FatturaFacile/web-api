// <copyright file="CashPoolFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The fields shared by the creation and the change of a cash pool.</summary>
public abstract record CashPoolFields
{
    /// <summary>Gets the pool code; absent generates the next one (creation only).</summary>
    public Optional<string?> PoolCode { get; init; }

    /// <summary>Gets the name of the pool.</summary>
    public Optional<string?> PoolName { get; init; }

    /// <summary>Gets the holding company of the group.</summary>
    public Optional<Guid?> GroupHoldingCompanyId { get; init; }

    /// <summary>Gets the currency of the pool.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the master (header) bank account.</summary>
    public Optional<Guid?> HeaderMasterAccountId { get; init; }

    /// <summary>Gets the pooling technique.</summary>
    public Optional<string?> PoolingType { get; init; }

    /// <summary>Gets the target balance, required for a target balancing pool.</summary>
    public Optional<decimal?> TargetBalanceAmount { get; init; }

    /// <summary>Gets the day count convention.</summary>
    public Optional<string?> DayCountConvention { get; init; }

    /// <summary>Gets the liquidation schedule.</summary>
    public Optional<JsonElement?> QuarterLiquidationSchedule { get; init; }

    /// <summary>Gets what an activation does with a safe harbour breach.</summary>
    public Optional<string?> SafeHarbourEnforcement { get; init; }

    /// <summary>Gets the rule of the lending rate.</summary>
    public Optional<RateRuleInput?> IntercompanyLendingRateRule { get; init; }

    /// <summary>Gets the rule of the borrowing rate.</summary>
    public Optional<RateRuleInput?> IntercompanyBorrowingRateRule { get; init; }
}
