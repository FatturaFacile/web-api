// <copyright file="LiquiditySettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>
/// The liquidity planning settings of one tenant: jurisdiction (CO 725 for Switzerland, Art. 2446/2447 c.c. for Italy), share
/// capital, thresholds of the early-warning indicators and of the alert notifications. The Laravel table "lp_settings".
/// </summary>
public sealed class LiquiditySettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction of the capital rules, CH or IT.</summary>
    public string Jurisdiction { get; set; } = "IT";

    /// <summary>Gets or sets the share capital.</summary>
    public decimal? ShareCapital { get; set; }

    /// <summary>Gets or sets the legal minimum capital.</summary>
    public decimal? LegalMinimumCapital { get; set; }

    /// <summary>Gets or sets the minimum liquidity the forecast must keep.</summary>
    public decimal MinimumLiquidity { get; set; }

    /// <summary>Gets or sets the DSCR below which the alert is critical.</summary>
    public decimal DscrCriticalThreshold { get; set; } = 1.00m;

    /// <summary>Gets or sets the DSCR below which the alert is a warning.</summary>
    public decimal DscrWarningThreshold { get; set; } = 1.20m;

    /// <summary>Gets or sets the highest accepted PFN / EBITDA ratio.</summary>
    public decimal MaxPfnEbitda { get; set; } = 3.50m;

    /// <summary>Gets or sets the EBITDA that replaces the computed one.</summary>
    public decimal? EbitdaOverride { get; set; }

    /// <summary>Gets or sets the net equity that replaces the computed one.</summary>
    public decimal? NetEquityOverride { get; set; }

    /// <summary>Gets or sets the hours before the same alert notifies again.</summary>
    public int AlertCooldownHours { get; set; } = 24;

    /// <summary>Gets or sets the e-mail addresses of the alerts, as a JSON array.</summary>
    public string? NotifyEmailsJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the alerts are sent by e-mail.</summary>
    public bool EmailAlertsEnabled { get; set; } = true;

    /// <summary>Gets or sets the days the customers pay late on average.</summary>
    public int CollectionBehaviorDays { get; set; }

    /// <summary>Gets or sets the monthly payroll that replaces the computed one.</summary>
    public decimal? PayrollMonthlyOverride { get; set; }

    /// <summary>Gets or sets the day of the month the salaries are paid.</summary>
    public int PayrollPayDay { get; set; } = 27;

    /// <summary>Gets or sets the monthly estimate of the taxes.</summary>
    public decimal? TaxMonthlyEstimate { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
