// <copyright file="FrontierRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// The rules of the Switzerland-Italy agreement of 23 December 2020 (in force 17 July 2023, applied from 1 January 2024,
/// Italian Law 13 June 2023 n. 83) and of the teleworking protocol, as the parameters of a year. The statutory figures are the
/// defaults.
/// </summary>
public sealed record FrontierRules
{
    /// <summary>Gets the shared statutory rules.</summary>
    public static FrontierRules Default { get; } = new();

    /// <summary>Gets the Swiss cantons of the border zone.</summary>
    public IReadOnlyList<string> BorderCantons { get; init; } = ["GR", "TI", "VS"];

    /// <summary>Gets the withholding tariff letters of the old regime.</summary>
    public IReadOnlyList<string> OldRegimeTariffs { get; init; } = ["A", "B", "C", "H"];

    /// <summary>Gets the withholding tariff letters of the new regime.</summary>
    public IReadOnlyList<string> NewRegimeTariffs { get; init; } = ["R", "S", "T", "U"];

    /// <summary>Gets the last day of the transitional regime.</summary>
    public DateOnly TransitionalTo { get; init; } = new(2023, 7, 17);

    /// <summary>Gets the nights a worker may spend away from home in a year.</summary>
    public int MaximumNightsAway { get; init; } = 45;

    /// <summary>Gets the euro of income exempt in Italy for the new frontier workers.</summary>
    public decimal FranchigiaEur { get; init; } = 10000m;

    /// <summary>Gets the share of the Swiss withholding tax the new regime keeps, in percent.</summary>
    public decimal SwissSharePercent { get; init; } = 80m;

    /// <summary>Gets the IRPEF scale, ascending; the last bracket has no upper limit.</summary>
    public IReadOnlyList<FrontierIrpefBracket> IrpefBrackets { get; init; } =
    [
        new(Upto: 28000m, Rate: 23m),
        new(Upto: 50000m, Rate: 33m),
        new(Upto: null, Rate: 43m),
    ];

    /// <summary>Gets the teleworking ratio from which a worker is in the warning zone, in percent.</summary>
    public decimal WarningPercent { get; init; } = 20m;

    /// <summary>Gets the teleworking ratio from which a worker is at risk, in percent.</summary>
    public decimal CriticalPercent { get; init; } = 23m;

    /// <summary>Gets the teleworking ratio from which the frontier status is lost, in percent.</summary>
    public decimal BreachPercent { get; init; } = 25m;

    /// <summary>
    /// Gets the share of working time from home, in percent, from which social security moves to the state of residence
    /// (multilateral framework agreement on cross-border telework: below 50 % it stays with the state of the employer).
    /// </summary>
    public decimal SocialSecurityThresholdPercent { get; init; } = 50m;

    /// <summary>Gets the first day the teleworking limits apply.</summary>
    public DateOnly TeleworkValidFrom { get; init; } = new(2024, 1, 1);

    /// <summary>Gets the average CHF/EUR rate of the year, when it is known.</summary>
    public decimal? ChfEurRate { get; init; }
}
