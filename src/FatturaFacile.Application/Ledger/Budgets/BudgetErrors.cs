// <copyright file="BudgetErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The errors of the budgets. The code is the key under "problems" in the translations.
/// </summary>
public static class BudgetErrors
{
    /// <summary>
    /// The code of a budget that does not exist (or belongs to another tenant).
    /// </summary>
    public const string BudgetNotFound = "ledger_budget_not_found";

    /// <summary>
    /// The message of an approved budget whose lines are replaced.
    /// </summary>
    public const string LockedMessage = "An approved budget cannot be changed: create a new version instead.";

    /// <summary>
    /// The message of a budget name that is already used in the fiscal year.
    /// </summary>
    public const string NameTakenMessage = "The name has already been taken.";

    /// <summary>
    /// Builds the error of a budget that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(BudgetNotFound, "The budget does not exist.", parameters: null);

    /// <summary>
    /// Builds the validation error of the lines of an approved budget.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Locked() =>
        RequestValidationException.ForField("lines", LockedMessage);
}
