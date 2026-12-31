// <copyright file="FiscalCalendarRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The limits and the constants of the fiscal calendar (Laravel "StoreFiscalYearRequest", "StoreFiscalPeriodRequest",
/// "PeriodClosingService").
/// </summary>
public static class FiscalCalendarRules
{
    /// <summary>
    /// The longest year code.
    /// </summary>
    public const int YearCodeMaxLength = 20;

    /// <summary>
    /// The longest period name.
    /// </summary>
    public const int PeriodNameMaxLength = 100;

    /// <summary>
    /// The first period number.
    /// </summary>
    public const int FirstPeriodNumber = 1;

    /// <summary>
    /// The last regular (monthly) period number.
    /// </summary>
    public const int LastRegularPeriodNumber = 12;

    /// <summary>
    /// The number of the adjustment period that closing entries prefer over the last regular period.
    /// </summary>
    public const int AdjustmentPeriodNumber = 13;

    /// <summary>
    /// The shortest reason of a reopened year.
    /// </summary>
    public const int ReopenReasonMinLength = 3;

    /// <summary>
    /// The longest reason of a reopened year.
    /// </summary>
    public const int ReopenReasonMaxLength = 500;

    /// <summary>
    /// The longest AGM resolution reference.
    /// </summary>
    public const int ResolutionReferenceMaxLength = 190;

    /// <summary>
    /// The longest title of a close task.
    /// </summary>
    public const int TaskTitleMaxLength = 190;

    /// <summary>
    /// The longest description of a close task.
    /// </summary>
    public const int TaskDescriptionMaxLength = 1000;

    /// <summary>
    /// The longest completion note of a close task.
    /// </summary>
    public const int TaskNoteMaxLength = 1000;

    /// <summary>
    /// Gets the subledgers locked when a period is closed.
    /// </summary>
    public static IReadOnlyList<string> SubledgerModules { get; } = ["GL", "AR", "AP", "INVENTORY", "PAYROLL", "FIXED_ASSETS", "PROJECTS"];

    /// <summary>
    /// Gets the subledgers that must be closed before the general ledger of a period or year.
    /// </summary>
    public static IReadOnlyList<string> ControlledSubledgers { get; } = ["AR", "AP", "INVENTORY", "FIXED_ASSETS"];

    /// <summary>
    /// Gets the stages of the year-end workflow by number (1 to 4).
    /// </summary>
    public static IReadOnlyList<string> YearEndStages { get; } = ["period_lock", "net_result", "closing", "opening"];
}
