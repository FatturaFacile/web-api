// <copyright file="PayrollPostingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// The refusals of a payroll posting (Laravel "PayrollPostingException": 422, field "payroll_posting") and the 404 of a run that never
/// reached the ledger.
/// </summary>
public static class PayrollPostingErrors
{
    /// <summary>
    /// The field the refusals are reported under.
    /// </summary>
    public const string Field = "payroll_posting";

    /// <summary>
    /// The code of the 404 of a payroll run without a posting.
    /// </summary>
    public const string PostingNotFound = "ledger_payroll_posting_not_found";

    /// <summary>
    /// Builds the error of a run without a posting.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(PostingNotFound, "The payroll posting does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an account that is not configured.
    /// </summary>
    /// <param name="role">The role of the account, as the text of the message.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException MissingAccount(string role) =>
        Refuse($"Payroll posting refused: configure the {role} account in the payroll ledger settings.");

    /// <summary>
    /// Builds the error of a wage type that has no account.
    /// </summary>
    /// <param name="code">The wage type code.</param>
    /// <param name="kind">The kind of the wage type.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException UnmappedWageType(string code, string kind) =>
        Refuse($"Payroll posting refused: wage type {code} ({kind}) has no account. Map it in the payroll ledger settings.");

    /// <summary>
    /// Builds the error of a run in a foreign currency.
    /// </summary>
    /// <param name="currency">The currency of the run.</param>
    /// <param name="accountingCurrency">The accounting currency.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException ForeignCurrency(string currency, string accountingCurrency) =>
        Refuse($"Payroll posting refused: the run is in {currency}, the accounting currency is {accountingCurrency}.");

    /// <summary>
    /// Builds the error of a run that does not balance.
    /// </summary>
    /// <param name="difference">The difference, rounded to cents.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Unbalanced(string difference) =>
        Refuse($"Payroll posting refused: the run does not balance, difference {difference}.");

    /// <summary>
    /// Builds the error of a run in a status that cannot be posted.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException WrongStatus(string status) =>
        Refuse($"A payroll run in status [{status}] cannot be posted.");

    /// <summary>
    /// Reads the reason out of a refusal, to keep it on the posting.
    /// </summary>
    /// <param name="error">The refusal.</param>
    /// <returns>The first message, or the message of the exception when it carries none.</returns>
    public static string ReasonOf(RequestValidationException error)
    {
        ArgumentNullException.ThrowIfNull(error);
        var first = error.Errors.Values.SelectMany(messages => messages).FirstOrDefault();
        return first ?? error.Message;
    }

    private static RequestValidationException Refuse(string message) => RequestValidationException.ForField(Field, message);
}
