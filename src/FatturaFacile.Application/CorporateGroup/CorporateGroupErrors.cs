// <copyright file="CorporateGroupErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The refusals of the corporate group module.</summary>
public static class CorporateGroupErrors
{
    /// <summary>The company does not exist in the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CompanyNotFound() => new("company_not_found", "Company not found.", parameters: null);

    /// <summary>The site does not belong to the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SiteNotFound() => new("company_site_not_found", "Company site not found.", parameters: null);

    /// <summary>The user is not a member of the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException MemberNotFound() => new("company_member_not_found", "Company member not found.", parameters: null);

    /// <summary>The user holds no such permission on the company.</summary>
    /// <param name="permission">The missing permission.</param>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException PermissionDenied(string permission) => new(
        "company_permission_denied",
        "Missing permission: " + permission + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["permission"] = permission });

    /// <summary>The action is reserved to the owner and the administrators of the tenant.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException AdministratorRequired() =>
        new("company_admin_required", "Only the owner and the administrators of the organization can do this.");

    /// <summary>The intercompany operation does not exist in the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TransactionNotFound() => new("corporate_ic_transaction_not_found", "Intercompany transaction not found.", parameters: null);

    /// <summary>The consolidation run does not exist in the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RunNotFound() => new("corporate_consolidation_run_not_found", "Consolidation run not found.", parameters: null);

    /// <summary>One of the companies of an operation is not active.</summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException CompanyInactive() =>
        new("corporate_ic_company_inactive", "Both companies must be active.", parameters: null);

    /// <summary>The companies do not book in the currency of the operation.</summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException CurrencyMismatch() => new(
        "corporate_ic_currency_mismatch",
        "Cross-currency intercompany transactions are not supported: both companies must book in the transaction currency.",
        parameters: null);

    /// <summary>A company lacks an account needed by the postings.</summary>
    /// <param name="company">The company code.</param>
    /// <param name="field">The accounting setting.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException AccountMissing(string company, string field) => new(
        "corporate_ic_account_missing",
        "Company " + company + " has no '" + field + "' configured for intercompany postings.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["company"] = company, ["field"] = field });

    /// <summary>The operation is cancelled already.</summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException AlreadyCancelled() =>
        new("corporate_ic_already_cancelled", "The intercompany transaction is already cancelled.", parameters: null);

    /// <summary>No company of the request takes part in a line-by-line consolidation.</summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException NoCompanyToConsolidate() =>
        new("corporate_consolidation_no_company", "No company to consolidate.", parameters: null);

    /// <summary>A rate into the group currency is missing.</summary>
    /// <param name="currency">The currency of the figures.</param>
    /// <param name="group">The group currency.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException RateMissing(string currency, string group) => new(
        "corporate_consolidation_rate_missing",
        "An exchange rate from " + currency + " to " + group + " is required.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["currency"] = currency, ["group"] = group });
}
