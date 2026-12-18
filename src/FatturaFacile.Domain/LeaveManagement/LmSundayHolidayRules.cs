// <copyright file="LmSundayHolidayRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>What happens to a holiday that falls on a Sunday.</summary>
public static class LmSundayHolidayRules
{
    /// <summary>Paid or replaced by a day off.</summary>
    public const string CompensatoryPayOrDay = "compensatory_pay_or_day";

    /// <summary>Paid.</summary>
    public const string CompensatoryPay = "compensatory_pay";

    /// <summary>Nothing.</summary>
    public const string None = "none";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [CompensatoryPayOrDay, CompensatoryPay, None];
}
