// <copyright file="GroupConsolidationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The refusals of the group consolidation module; the codes are those of the "CONS.ERR" keys of the frontend.</summary>
public static class GroupConsolidationErrors
{
    /// <summary>The perimeter does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException PerimeterNotFound() => new("perimeter_not_found", "Consolidation perimeter not found.", parameters: null);

    /// <summary>The node does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NodeNotFound() => new("node_not_found", "Ownership node not found.", parameters: null);

    /// <summary>The code is in use.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PerimeterCodeTaken() => new("perimeter_code_taken", "A perimeter with this code already exists.");

    /// <summary>A change of a finalized perimeter.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PerimeterFinalized() => new("perimeter_finalized", "The perimeter is finalized: reopen it to change it.");

    /// <summary>The node code is in use.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NodeCodeTaken() => new("node_code_taken", "A node with this code already exists.");

    /// <summary>The node has subsidiaries.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NodeHasChildren() => new("node_has_children", "The node has subsidiaries: remove them first.");

    /// <summary>The parent is outside the perimeter.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ParentNotFound() => new("parent_not_found", "The parent is not part of the perimeter.");

    /// <summary>The parent is a subsidiary of the node.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException OwnershipCycle() => new("ownership_cycle", "The ownership chain contains a cycle.");

    /// <summary>The company is not accessible.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CompanyNotFound() => new("company_not_found", "Company not found.");

    /// <summary>The error "node_is_external".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NodeIsExternal() => new("node_is_external", "The entity has no books here: import its package.");

    /// <summary>The error "ledger_empty".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException LedgerEmpty() => new("ledger_empty", "The books hold no balance in the period.");

    /// <summary>The error "package_empty".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageEmpty() => new("package_empty", "The package holds no row.");

    /// <summary>The error "package_unreadable".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageUnreadable() => new("package_unreadable", "The file cannot be read.");

    /// <summary>The error "package_json_invalid".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageJsonInvalid() => new("package_json_invalid", "The JSON document is not valid.");

    /// <summary>The error "package_too_large".</summary>
    /// <param name="max">The max.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageTooLarge(int max) =>
        new("package_too_large", "The package holds too many rows.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = max });

    /// <summary>The error "package_header_missing".</summary>
    /// <param name="column">The column.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageHeaderMissing(string column) =>
        new("package_header_missing", "A required column is missing.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["column"] = column });

    /// <summary>The error "package_row_invalid".</summary>
    /// <param name="row">The row.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageRowInvalid(int row) =>
        new("package_row_invalid", "A row is not valid.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row });

    /// <summary>The error "package_number_invalid".</summary>
    /// <param name="row">The row.</param>
    /// <param name="value">The value.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageNumberInvalid(int row, string value) =>
        new("package_number_invalid", "A number is not valid.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row, ["value"] = value });

    /// <summary>The error "package_nature_invalid".</summary>
    /// <param name="row">The row.</param>
    /// <param name="value">The value.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageNatureInvalid(int row, string value) =>
        new("package_nature_invalid", "A nature is not valid.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row, ["value"] = value });

    /// <summary>The error "package_nature_missing".</summary>
    /// <param name="row">The row.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageNatureMissing(int row) =>
        new("package_nature_missing", "The nature of an account cannot be determined.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row });

    /// <summary>The error "package_ic_tag_invalid".</summary>
    /// <param name="row">The row.</param>
    /// <param name="value">The value.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageIcTagInvalid(int row, string value) =>
        new("package_ic_tag_invalid", "An intercompany tag is not valid.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row, ["value"] = value });

    /// <summary>The error "package_counterparty_unknown".</summary>
    /// <param name="row">The row.</param>
    /// <param name="value">The value.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException PackageCounterpartyUnknown(int row, string value) =>
        new("package_counterparty_unknown", "A counterparty is not an entity of the perimeter.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["row"] = row, ["value"] = value });

    /// <summary>The error "journal_lines_missing".</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException JournalLinesMissing() => new("journal_lines_missing", "A journal needs at least two lines.");

    /// <summary>The error "journal_line_invalid".</summary>
    /// <param name="line">The line.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException JournalLineInvalid(int line) =>
        new("journal_line_invalid", "A line needs either a debit or a credit.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["line"] = line });

    /// <summary>The error "journal_unbalanced".</summary>
    /// <param name="debit">The debit.</param>
    /// <param name="credit">The credit.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException JournalUnbalanced(string debit, string credit) =>
        new("journal_unbalanced", "Debit and credit differ.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["debit"] = debit, ["credit"] = credit });

    /// <summary>The error "journal_not_found".</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException JournalNotFound() => new("journal_not_found", "Journal not found.", parameters: null);

    /// <summary>The error "journal_is_automatic".</summary>
    /// <returns>The exception.</returns>
    public static ConflictException JournalIsAutomatic() => new("journal_is_automatic", "An automatic journal is replaced by the next run.");

    /// <summary>The error "perimeter_not_executed".</summary>
    /// <returns>The exception.</returns>
    public static ConflictException PerimeterNotExecuted() => new("perimeter_not_executed", "Run the eliminations first.");

    /// <summary>The error "perimeter_not_finalized".</summary>
    /// <returns>The exception.</returns>
    public static ConflictException PerimeterNotFinalized() => new("perimeter_not_finalized", "The perimeter is not finalized.");

    /// <summary>The error "consolidation_not_executed".</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ConsolidationNotExecuted() => new("consolidation_not_executed", "The consolidation has not been run.");

    /// <summary>The error "unresolved_variances".</summary>
    /// <param name="variances">The variances.</param>
    /// <returns>The exception.</returns>
    public static ConflictException UnresolvedVariances(int variances) =>
        new("unresolved_variances", "There are unresolved differences.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["variances"] = variances });

    /// <summary>The error "lot_not_found".</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException LotNotFound() => new("lot_not_found", "Lot not found.", parameters: null);

    /// <summary>The error "lot_nodes_invalid".</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException LotNodesInvalid() => new("lot_nodes_invalid", "Seller and buyer must be two different entities of the perimeter.");

    /// <summary>The error "lot_margin_missing".</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException LotMarginMissing() => new("lot_margin_missing", "Give the carrying value of the seller or the margin.");

    /// <summary>The write-down of an entity that has no goodwill: not part of the perimeter, or the holding.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NodeNotSubsidiary() => new("node_not_found", "The entity is not a subsidiary of the perimeter.");

    /// <summary>The error "impairment_amount_invalid".</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ImpairmentAmountInvalid() => new("impairment_amount_invalid", "The write-down amount must be positive.");

    /// <summary>The error "impairment_year_invalid".</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ImpairmentYearInvalid() => new("impairment_year_invalid", "Invalid fiscal year for the write-down.");

    /// <summary>The error "column_invalid".</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ColumnInvalid() => new("column_invalid", "Invalid column.");

    /// <summary>The error "rates_incomplete".</summary>
    /// <param name="currency">The currency without rates.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException RatesIncomplete(string currency) =>
        new("rates_incomplete", "Exchange rates are missing.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["currency"] = currency });

    /// <summary>The error "validation_failed".</summary>
    /// <param name="errors">The errors.</param>
    /// <param name="first">The first.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ValidationFailed(int errors, string first) =>
        new("validation_failed", "The perimeter fails the pre-run checks.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["errors"] = errors, ["first"] = first });
}
