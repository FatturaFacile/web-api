// <copyright file="TimeBankEntryTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of line of the time bank ledger.</summary>
public static class TimeBankEntryTypes
{
    /// <summary>The opening balance, entered once per employee when the time bank starts.</summary>
    public const string Opening = "opening";

    /// <summary>Overtime converted into time off credit.</summary>
    public const string OvertimeCredit = "overtime_credit";

    /// <summary>Time off taken against the bank.</summary>
    public const string TimeOffDebit = "time_off_debit";

    /// <summary>A manual correction, positive or negative.</summary>
    public const string Adjustment = "adjustment";

    /// <summary>The booking of a credit that has lapsed.</summary>
    public const string Expiry = "expiry";
}
