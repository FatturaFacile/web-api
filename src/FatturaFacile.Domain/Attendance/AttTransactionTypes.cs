// <copyright file="AttTransactionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The kinds of postings of the time bank.</summary>
public static class AttTransactionTypes
{
    /// <summary>The first posting of a day.</summary>
    public const string DailyDelta = "daily_delta";

    /// <summary>The difference posted when a day was computed again.</summary>
    public const string Adjustment = "adjustment";

    /// <summary>Overtime paid out with the payroll.</summary>
    public const string PayrollPayout = "payroll_payout";

    /// <summary>Time credited by hand.</summary>
    public const string Accrual = "accrual";

    /// <summary>Time taken as time off.</summary>
    public const string Usage = "usage";

    /// <summary>A correction entered by the personnel office.</summary>
    public const string ManualAdjustment = "manual_adjustment";

    /// <summary>A posting of the monthly close.</summary>
    public const string MonthlyClose = "monthly_close";

    /// <summary>Gets the kinds.</summary>
    public static IReadOnlyList<string> All { get; } = [DailyDelta, Adjustment, PayrollPayout, Accrual, Usage, ManualAdjustment, MonthlyClose];

    /// <summary>Gets the kinds the personnel office may post by hand.</summary>
    public static IReadOnlyList<string> Manual { get; } = [Accrual, Usage, PayrollPayout, ManualAdjustment, MonthlyClose];
}
