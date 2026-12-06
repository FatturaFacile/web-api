// <copyright file="AccountingTemplateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// The errors of the accounting templates (Laravel "general_ledger_errors.template.*"). The codes are the keys under
/// "problems" in the translations.
/// </summary>
public static class AccountingTemplateErrors
{
    /// <summary>
    /// The code of a template that does not exist (or belongs to another tenant).
    /// </summary>
    public const string NotFound = "ledger_accounting_template_not_found";

    /// <summary>
    /// The code of a system template that cannot be changed or deleted.
    /// </summary>
    public const string SystemReadonly = "ledger_accounting_template_system_readonly";

    /// <summary>
    /// The message of lines that do not balance for the amounts.
    /// </summary>
    public const string UnbalancedMessage = "The template lines do not balance for these amounts.";

    /// <summary>
    /// The message of a missing tax rate.
    /// </summary>
    public const string RateRequiredMessage = "This template taxes the amount: a tax rate is required.";

    /// <summary>
    /// Builds the error of a template that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(NotFound, "The accounting template does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a system template that is changed or deleted.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException ReadOnly() =>
        new(SystemReadonly, "A system template cannot be changed or deleted.");

    /// <summary>
    /// Builds the validation error of lines that do not balance.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Unbalanced() =>
        RequestValidationException.ForField("amount", UnbalancedMessage);

    /// <summary>
    /// Builds the validation error of an amount that is not positive.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException AmountRequired() =>
        RequestValidationException.ForField("amount", "A positive amount is required.");

    /// <summary>
    /// Builds the validation error of a missing tax rate.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException RateRequired() =>
        RequestValidationException.ForField("tax_rate", RateRequiredMessage);

    /// <summary>
    /// Builds the validation error of parameters that no account of the tenant was found for.
    /// </summary>
    /// <param name="keys">The parameter keys without an account.</param>
    /// <returns>The error (422), one entry per parameter under "accounts.{key}".</returns>
    public static RequestValidationException UnknownAccounts(IEnumerable<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        var errors = keys.ToDictionary(
            key => "accounts." + key,
            key => (IReadOnlyList<string>)[$"No account of this tenant was found for the parameter \"{key}\"."],
            StringComparer.Ordinal);
        return new RequestValidationException(errors);
    }
}
