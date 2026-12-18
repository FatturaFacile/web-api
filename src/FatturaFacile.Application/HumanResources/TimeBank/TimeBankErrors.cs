// <copyright file="TimeBankErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>The errors of the time bank.</summary>
public static class TimeBankErrors
{
    /// <summary>The employee already has an opening balance.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OpeningExists() =>
        new("hr_time_bank_opening_exists", "minutes", "The opening balance of this employee was already entered.");

    /// <summary>The balance does not cover the time off.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InsufficientBalance() =>
        new("hr_time_bank_insufficient_balance", "minutes", "The balance of the time bank does not cover this time off.");
}
