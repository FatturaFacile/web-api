// <copyright file="StatutoryErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The refusals of the statutory statements; the codes are those of the "statutoryFinancials.error" keys of the frontend.</summary>
public static class StatutoryErrors
{
    /// <summary>The dossier does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DossierNotFound() => new("statutory_dossier_not_found", "Statutory dossier not found.", parameters: null);

    /// <summary>The fiscal year does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException FiscalYearNotFound() => new("fiscal_year_not_found", "The fiscal year does not exist.", parameters: null);

    /// <summary>The standard is unknown.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException UnsupportedStandard(string standard) =>
        new("unsupported_standard", "The chosen accounting standard is not supported.", Parameters(("standard", standard)));

    /// <summary>The comparative year equals the reporting year.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ComparativeYearSame() =>
        new("comparative_year_same", "The comparative year must differ from the reporting year.");

    /// <summary>The standard does not allow the income statement method.</summary>
    /// <param name="method">The method.</param>
    /// <param name="standard">The standard.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException MethodNotAllowed(string method, string standard) =>
        new("income_statement_method_not_allowed", "The chosen standard does not allow this income statement method.", Parameters(("method", method), ("standard", standard)));

    /// <summary>The status change is not allowed.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException TransitionNotAllowed(string from, string to) =>
        new("transition_not_allowed", "This status change is not allowed from the current status of the dossier.", Parameters(("from", from), ("to", to)));

    /// <summary>A filing without a valid XBRL instance.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException FilingRequiresValidXbrl() =>
        new("filing_requires_valid_xbrl", "Filing requires a valid XBRL instance: export and validate the package.");

    /// <summary>The dossier is locked or filed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception (409).</returns>
    public static ConflictException DossierLocked(string status) =>
        new("dossier_locked", "The dossier is locked or filed and cannot be changed.", Parameters(("status", status)));

    /// <summary>The statements have not been generated.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException StatementsNotGenerated() => new("statements_not_generated", "Generate the statements first.");

    /// <summary>The notes have not been populated.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NotesNotPopulated() => new("notes_not_populated", "Populate the notes first.");

    /// <summary>The document does not exist or its file is gone.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ArtifactMissing() => new("artifact_missing", "The file of the document is no longer available.", parameters: null);

    /// <summary>The stored file no longer matches the recorded hash.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException ArtifactAltered() =>
        new("artifact_integrity_failed", "The stored file no longer matches its recorded hash.", new Dictionary<string, object?>(StringComparer.Ordinal));

    private static Dictionary<string, object?> Parameters(params (string Name, string Value)[] values) =>
        values.ToDictionary(v => v.Name, v => (object?)v.Value, StringComparer.Ordinal);
}
