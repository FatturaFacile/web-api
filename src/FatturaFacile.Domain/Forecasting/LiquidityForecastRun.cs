// <copyright file="LiquidityForecastRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Forecasting;

/// <summary>A stored liquidity projection: the daily buckets, the drivers behind them and the what-if overrides.</summary>
public sealed class LiquidityForecastRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the run.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets when the run was computed.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>Gets or sets the days projected.</summary>
    public int HorizonDays { get; set; }

    /// <summary>Gets or sets the currency of the balances.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the cash on the first day.</summary>
    public decimal StartingCashBalance { get; set; }

    /// <summary>Gets or sets the daily buckets as JSON.</summary>
    public string DailyProjectionsJson { get; set; } = "[]";

    /// <summary>Gets or sets the key drivers as JSON.</summary>
    public string KeyDriversJson { get; set; } = "{}";

    /// <summary>Gets or sets the what-if overrides as JSON; null for a run without overrides.</summary>
    public string? WhatIfParametersJson { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
