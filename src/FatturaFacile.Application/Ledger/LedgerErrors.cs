// <copyright file="LedgerErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// The errors of the general ledger (Laravel "lang/*/general_ledger_errors.php"). The codes are the keys under "problems" in
/// the translations; the placeholders are ":code", ":standard" and ":template".
/// </summary>
public static class LedgerErrors
{
    /// <summary>
    /// The code of an account that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string AccountNotFound = "ledger_account_not_found";

    /// <summary>
    /// The code of a cost center that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string CostCenterNotFound = "ledger_cost_center_not_found";

    /// <summary>
    /// The code of a profit center that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string ProfitCenterNotFound = "ledger_profit_center_not_found";

    /// <summary>
    /// The code of a statement scheme that does not exist (or belongs to another tenant).
    /// </summary>
    public const string StatementSchemeNotFound = "ledger_statement_scheme_not_found";

    /// <summary>
    /// The code of an account mapping that does not exist (or belongs to another tenant or company).
    /// </summary>
    public const string MappingNotFound = "ledger_account_mapping_not_found";

    /// <summary>
    /// The code of a chart template that is not one of the standard templates.
    /// </summary>
    public const string ChartTemplateNotFound = "ledger_chart_template_not_found";

    /// <summary>
    /// The code of an account whose type or normal balance cannot change because it carries postings.
    /// </summary>
    public const string AccountTypeLocked = "ledger_account_type_locked";

    /// <summary>
    /// The code of an account whose code cannot change because it carries postings.
    /// </summary>
    public const string AccountCodeLocked = "ledger_account_code_locked";

    /// <summary>
    /// The code of an account that cannot be deleted because it carries postings.
    /// </summary>
    public const string AccountHasPostings = "ledger_account_has_postings";

    /// <summary>
    /// The code of an account that cannot be deleted because it has sub-accounts.
    /// </summary>
    public const string AccountHasSubAccounts = "ledger_account_has_sub_accounts";

    /// <summary>
    /// The code of an account that cannot be deleted because it is a default posting account.
    /// </summary>
    public const string AccountIsDefaultPosting = "ledger_account_is_default_posting";

    /// <summary>
    /// The field of the parent account in a validation error.
    /// </summary>
    public const string ParentField = "parent_account_id";

    /// <summary>
    /// The message of an account placed under itself or one of its sub-accounts.
    /// </summary>
    public const string ParentCycleMessage = "An account cannot be placed under itself or one of its sub-accounts.";

    /// <summary>
    /// The message of an account mapped to itself.
    /// </summary>
    public const string SelfMappingMessage = "An account cannot be mapped to itself.";

    /// <summary>
    /// The message of a mapping that already exists.
    /// </summary>
    public const string DuplicateMappingMessage = "A mapping between this source account and target already exists.";

    /// <summary>
    /// Builds the error of an account that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException AccountMissing() =>
        new(AccountNotFound, "The account does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a cost center that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException CostCenterMissing() =>
        new(CostCenterNotFound, "The cost center does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a profit center that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ProfitCenterMissing() =>
        new(ProfitCenterNotFound, "The profit center does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a statement scheme that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException StatementSchemeMissing() =>
        new(StatementSchemeNotFound, "The statement scheme does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an account mapping that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MappingMissing() =>
        new(MappingNotFound, "The account mapping does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a chart template that is not one of the standard templates.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException TemplateMissing() =>
        new(ChartTemplateNotFound, "The chart template does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an account whose type or normal balance would change although it carries postings.
    /// </summary>
    /// <param name="accountCode">The account code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException TypeLocked(string accountCode) =>
        new(AccountTypeLocked, $"Account {accountCode} already carries postings: its type and normal balance cannot change. Create a new account and reclassify with a journal.", Code(accountCode));

    /// <summary>
    /// Builds the error of an account whose code would change although it carries postings.
    /// </summary>
    /// <param name="accountCode">The account code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException CodeLocked(string accountCode) =>
        new(AccountCodeLocked, $"Account {accountCode} already carries postings: its account code cannot be changed.", Code(accountCode));

    /// <summary>
    /// Builds the error of an account that carries postings and is deleted.
    /// </summary>
    /// <param name="accountCode">The account code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException HasPostings(string accountCode) =>
        new(AccountHasPostings, $"Account {accountCode} carries postings: deactivate it (is_active = false) instead of deleting it.", Code(accountCode));

    /// <summary>
    /// Builds the error of an account with sub-accounts that is deleted.
    /// </summary>
    /// <param name="accountCode">The account code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException HasSubAccounts(string accountCode) =>
        new(AccountHasSubAccounts, $"Account {accountCode} has sub-accounts: move or delete them first.", Code(accountCode));

    /// <summary>
    /// Builds the error of a default posting account that is deleted.
    /// </summary>
    /// <param name="accountCode">The account code.</param>
    /// <returns>The error (409).</returns>
    public static ConflictException IsDefaultPosting(string accountCode) =>
        new(AccountIsDefaultPosting, $"Account {accountCode} is a default posting account: choose another one in the ledger settings first.", Code(accountCode));

    /// <summary>
    /// Builds the validation error of an account placed under itself or one of its sub-accounts.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException ParentCycle() =>
        RequestValidationException.ForField(ParentField, ParentCycleMessage);

    /// <summary>
    /// Builds the validation error of an account mapped to itself.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException SelfMapping() =>
        RequestValidationException.ForField("target_account_id", SelfMappingMessage);

    /// <summary>
    /// Builds the validation error of a mapping that already exists.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException DuplicateMapping() =>
        RequestValidationException.ForField("target_account_code", DuplicateMappingMessage);

    /// <summary>
    /// Builds the validation error of a mapping whose allocations exceed 100 percent.
    /// </summary>
    /// <param name="standard">The target standard.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException AllocationExceeded(string standard) =>
        RequestValidationException.ForField("allocation_percentage", $"Total allocation percentage for standard {standard} exceeds 100%.");

    /// <summary>
    /// Builds the validation error of a chart template that does not exist.
    /// </summary>
    /// <param name="key">The template key.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException TemplateNotFound(string key) =>
        RequestValidationException.ForField("template", $"The chart template {key} was not found.");

    private static Dictionary<string, object?> Code(string accountCode) =>
        new(StringComparer.Ordinal) { ["code"] = accountCode };
}
