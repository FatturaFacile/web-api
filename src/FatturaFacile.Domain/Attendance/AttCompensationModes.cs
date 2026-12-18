// <copyright file="AttCompensationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>How approved overtime is compensated at the monthly close.</summary>
public static class AttCompensationModes
{
    /// <summary>The overtime stays in the time bank as time off.</summary>
    public const string TimeBankGleitzeit = "time_bank_gleitzeit";

    /// <summary>The overtime leaves the bank and is paid with the payroll.</summary>
    public const string PayrollPayout = "payroll_payout";

    /// <summary>Gets the modes.</summary>
    public static IReadOnlyList<string> All { get; } = [TimeBankGleitzeit, PayrollPayout];
}
