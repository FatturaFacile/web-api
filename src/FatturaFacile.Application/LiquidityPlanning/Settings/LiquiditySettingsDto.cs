// <copyright file="LiquiditySettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>The liquidity planning settings of the tenant; amounts are decimal strings (Laravel "SettingsResource").</summary>
public sealed record LiquiditySettingsDto
{
    /// <summary>Gets the jurisdiction of the capital rules, CH or IT.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the share capital.</summary>
    public string? ShareCapital { get; init; }

    /// <summary>Gets the legal minimum capital.</summary>
    public string? LegalMinimumCapital { get; init; }

    /// <summary>Gets the minimum liquidity.</summary>
    public string MinimumLiquidity { get; init; } = "0.00";

    /// <summary>Gets the critical DSCR threshold.</summary>
    public string DscrCriticalThreshold { get; init; } = "1.00";

    /// <summary>Gets the warning DSCR threshold.</summary>
    public string DscrWarningThreshold { get; init; } = "1.20";

    /// <summary>Gets the highest accepted PFN / EBITDA ratio.</summary>
    public string MaxPfnEbitda { get; init; } = "3.50";

    /// <summary>Gets the EBITDA override.</summary>
    public string? EbitdaOverride { get; init; }

    /// <summary>Gets the net equity override.</summary>
    public string? NetEquityOverride { get; init; }

    /// <summary>Gets the hours before the same alert notifies again.</summary>
    public int AlertCooldownHours { get; init; }

    /// <summary>Gets the e-mail addresses of the alerts.</summary>
    public IReadOnlyList<string> NotifyEmails { get; init; } = [];

    /// <summary>Gets a value indicating whether the alerts are sent by e-mail.</summary>
    public bool EmailAlertsEnabled { get; init; }

    /// <summary>Gets the days the customers pay late on average.</summary>
    public int CollectionBehaviorDays { get; init; }

    /// <summary>Gets the monthly payroll override.</summary>
    public string? PayrollMonthlyOverride { get; init; }

    /// <summary>Gets the day of the month the salaries are paid.</summary>
    public int PayrollPayDay { get; init; }

    /// <summary>Gets the monthly estimate of the taxes.</summary>
    public string? TaxMonthlyEstimate { get; init; }
}
