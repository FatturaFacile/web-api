// <copyright file="AccrualErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The errors of the accruals and deferrals (Laravel "general_ledger_errors.accrual.*").
/// </summary>
public static class AccrualErrors
{
    /// <summary>
    /// The code of an accrual that does not exist.
    /// </summary>
    public const string AccrualNotFound = "ledger_accrual_not_found";

    /// <summary>
    /// The message of a share that rounds to nothing.
    /// </summary>
    public const string NothingToPostMessage = "The share at the cut-off date is zero: nothing to post.";

    /// <summary>
    /// The message of an item that already has its closing entry.
    /// </summary>
    public const string AlreadyPosted = "A closing entry has already been posted for this item and cut-off date.";

    /// <summary>
    /// The message of an entry that is not linked to an accrual.
    /// </summary>
    public const string NoClosingEntry = "No closing journal entry linked.";

    /// <summary>
    /// The message of a reversal that is already posted.
    /// </summary>
    public const string ReversalAlreadyPosted = "Reversal already posted.";

    /// <summary>
    /// Builds the error of an accrual that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(AccrualNotFound, "The accrual does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a cut-off date outside the coverage.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException CutoffOutsideCoverage() =>
        RequestValidationException.ForField("cutoff_date", "The cut-off date must fall within the coverage, before its last day.");

    /// <summary>
    /// Builds the error of a share that rounds to nothing.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException NothingToPost() =>
        RequestValidationException.ForField("total_amount", NothingToPostMessage);

    /// <summary>
    /// Builds the message of an income statement account of the wrong type.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <param name="types">The account types the type accepts.</param>
    /// <returns>The message.</returns>
    public static string IncomeAccountType(string type, IReadOnlyList<string> types) =>
        $"For {type} the income statement account must be of type {string.Join(" / ", types)}.";

    /// <summary>
    /// Builds the message of a balance sheet account of the wrong type.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <param name="types">The account types the type accepts.</param>
    /// <returns>The message.</returns>
    public static string BalanceAccountType(string type, IReadOnlyList<string> types) =>
        $"For {type} the balance sheet account must be of type {string.Join(" / ", types)}.";

    /// <summary>
    /// Builds the message of an item without an income statement account.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <returns>The message.</returns>
    public static string MissingIncomeAccount(string type) => $"No income statement account resolved for [{type}].";

    /// <summary>
    /// Builds the message of an item without a balance sheet account.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <returns>The message.</returns>
    public static string MissingBalanceAccount(string type) =>
        $"Configure a default balance sheet account for [{type}] before generating closing entries.";

    /// <summary>
    /// Builds the message of a closing entry that is not posted.
    /// </summary>
    /// <param name="status">The status of the entry.</param>
    /// <returns>The message.</returns>
    public static string ClosingNotPosted(string status) => $"Closing entry status [{status}] is not posted.";

    /// <summary>
    /// Builds the error of an income statement account of the wrong type.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <param name="types">The account types the type accepts.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException IncomeAccountTypeError(string type, IReadOnlyList<string> types) =>
        RequestValidationException.ForField("income_statement_account_id", IncomeAccountType(type, types));

    /// <summary>
    /// Builds the error of a balance sheet account of the wrong type.
    /// </summary>
    /// <param name="type">The accrual type.</param>
    /// <param name="types">The account types the type accepts.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException BalanceAccountTypeError(string type, IReadOnlyList<string> types) =>
        RequestValidationException.ForField("balance_sheet_account_id", BalanceAccountType(type, types));

    /// <summary>
    /// Reads the reason of a refusal: the first field message of a validation failure, the message of any other error.
    /// </summary>
    /// <param name="exception">The refusal.</param>
    /// <returns>The reason.</returns>
    public static string MessageOf(DomainException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return exception is RequestValidationException { Errors.Count: > 0 } validation
            ? validation.Errors.Values.First()[0]
            : exception.Message;
    }
}
