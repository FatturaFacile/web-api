// <copyright file="LedgerSettingsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// The errors of the ledger settings and of the VAT settings (Laravel "general_ledger_errors.settings.*" and the accounting
/// policy).
/// </summary>
public static class LedgerSettingsErrors
{
    /// <summary>
    /// The code of a caller without an accounting role in the tenant.
    /// </summary>
    public const string AccountingRoleRequired = "ledger_accounting_role_required";

    /// <summary>
    /// Builds the validation error of a posting role bound to an account of a type the role does not accept.
    /// </summary>
    /// <param name="role">The posting role.</param>
    /// <param name="types">The accepted account types.</param>
    /// <returns>The error (422), reported under "posting_accounts.{role}".</returns>
    public static RequestValidationException PostingAccountType(string role, IEnumerable<string> types)
    {
        ArgumentNullException.ThrowIfNull(types);
        return RequestValidationException.ForField(
            "posting_accounts." + role,
            string.Format(CultureInfo.InvariantCulture, "The account for [{0}] must be an account of type {1} of this tenant.", role, string.Join(" / ", types)));
    }

    /// <summary>
    /// Builds the validation error of a provision account of a type that is not accepted.
    /// </summary>
    /// <param name="types">The accepted account types.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException FxProvisionAccountType(IEnumerable<string> types)
    {
        ArgumentNullException.ThrowIfNull(types);
        return RequestValidationException.ForField(
            "fx_unrealised_gain_provision_account_id",
            string.Format(CultureInfo.InvariantCulture, "The FX unrealised gain provision account must be of type {0} of this tenant.", string.Join(" / ", types)));
    }

    /// <summary>
    /// Builds the error of a caller who has no accounting role in the tenant.
    /// </summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException AccountingRoleMissing() =>
        new(AccountingRoleRequired, "The VAT settings need the owner, admin or accountant role of the tenant.");
}
