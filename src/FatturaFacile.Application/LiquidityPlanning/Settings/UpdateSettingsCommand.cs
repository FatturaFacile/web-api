// <copyright file="UpdateSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Settings;

/// <summary>Saves the liquidity planning settings of the tenant: creates the row the first time, replaces it afterwards (Laravel "SettingsRequest").</summary>
public sealed record UpdateSettingsCommand : ICommand<LiquiditySettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the jurisdiction, CH or IT.</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the share capital.</summary>
    public Optional<decimal?> ShareCapital { get; init; }

    /// <summary>Gets the legal minimum capital.</summary>
    public Optional<decimal?> LegalMinimumCapital { get; init; }

    /// <summary>Gets the minimum liquidity.</summary>
    public Optional<decimal?> MinimumLiquidity { get; init; }

    /// <summary>Gets the critical DSCR threshold.</summary>
    public Optional<decimal?> DscrCriticalThreshold { get; init; }

    /// <summary>Gets the warning DSCR threshold.</summary>
    public Optional<decimal?> DscrWarningThreshold { get; init; }

    /// <summary>Gets the highest accepted PFN / EBITDA ratio.</summary>
    public Optional<decimal?> MaxPfnEbitda { get; init; }

    /// <summary>Gets the EBITDA override.</summary>
    public Optional<decimal?> EbitdaOverride { get; init; }

    /// <summary>Gets the net equity override.</summary>
    public Optional<decimal?> NetEquityOverride { get; init; }

    /// <summary>Gets the hours before the same alert notifies again (1 to 720).</summary>
    public Optional<int?> AlertCooldownHours { get; init; }

    /// <summary>Gets the e-mail addresses of the alerts (at most 20).</summary>
    public Optional<IReadOnlyList<string>?> NotifyEmails { get; init; }

    /// <summary>Gets a value indicating whether the alerts are sent by e-mail.</summary>
    public Optional<bool?> EmailAlertsEnabled { get; init; }

    /// <summary>Gets the days the customers pay late on average (0 to 180).</summary>
    public Optional<int?> CollectionBehaviorDays { get; init; }

    /// <summary>Gets the monthly payroll override.</summary>
    public Optional<decimal?> PayrollMonthlyOverride { get; init; }

    /// <summary>Gets the day of the month the salaries are paid (1 to 28).</summary>
    public Optional<int?> PayrollPayDay { get; init; }

    /// <summary>Gets the monthly estimate of the taxes.</summary>
    public Optional<decimal?> TaxMonthlyEstimate { get; init; }
}
