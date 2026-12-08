// <copyright file="SwissVatRefusals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// The refusals of the Swiss VAT API (configuration, tax codes and input tax adjustments), with the codes the translations use.
/// </summary>
public static class SwissVatRefusals
{
    /// <summary>
    /// The code of a tax code that does not exist.
    /// </summary>
    public const string TaxCodeNotFound = "swiss_vat_tax_code_not_found";

    /// <summary>
    /// The code of an adjustment that does not exist.
    /// </summary>
    public const string AdjustmentNotFound = "swiss_vat_adjustment_not_found";

    /// <summary>
    /// The code of an approved adjustment that cannot be changed.
    /// </summary>
    public const string AdjustmentLocked = "swiss_vat_adjustment_locked";

    /// <summary>
    /// The code of a return that does not exist.
    /// </summary>
    public const string ReturnNotFound = "swiss_vat_return_not_found";

    /// <summary>
    /// The code of an XML export that does not exist.
    /// </summary>
    public const string ExportNotFound = "swiss_vat_export_not_found";

    /// <summary>
    /// The code of a reverse-charge entry that does not exist.
    /// </summary>
    public const string BezugsteuerNotFound = "swiss_vat_bezugsteuer_not_found";

    /// <summary>
    /// The code of a declared reverse-charge entry that cannot be changed.
    /// </summary>
    public const string BezugsteuerDeclared = "swiss_vat_bezugsteuer_declared";

    /// <summary>
    /// The code of a finalized return that cannot be calculated again.
    /// </summary>
    public const string ReturnFinalized = "swiss_vat_return_finalized";

    /// <summary>
    /// The code of a return that was not calculated yet.
    /// </summary>
    public const string ReturnNotCalculated = "swiss_vat_return_not_calculated";

    /// <summary>
    /// The code of a return whose quadratura checks failed.
    /// </summary>
    public const string QuadraturaFailed = "swiss_vat_quadratura_failed";

    /// <summary>
    /// The code of a return that still has reverse-charge entries awaiting a decision.
    /// </summary>
    public const string BezugsteuerPending = "swiss_vat_bezugsteuer_pending";

    /// <summary>
    /// The code of an export whose SuisseTax validation failed.
    /// </summary>
    public const string ExportValidationFailed = "swiss_vat_export_invalid";

    /// <summary>
    /// Creates the refusal of a return that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ReturnMissing() =>
        new(ReturnNotFound, "The Swiss VAT return does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of an XML export that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ExportMissing() =>
        new(ExportNotFound, "The Swiss VAT export does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a reverse-charge entry that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException BezugsteuerMissing() =>
        new(BezugsteuerNotFound, "The reverse-charge entry does not exist.", parameters: null);

    /// <summary>
    /// A declared reverse-charge entry cannot be changed.
    /// </summary>
    /// <returns>The conflict.</returns>
    public static ConflictException EntryDeclared() =>
        new(BezugsteuerDeclared, "A declared reverse-charge entry cannot be changed.");

    /// <summary>
    /// A finalized return cannot be calculated or finalized again.
    /// </summary>
    /// <param name="period">The label of the period.</param>
    /// <returns>The conflict.</returns>
    public static ConflictException ReturnLocked(string period) =>
        new(ReturnFinalized, $"The Swiss VAT return {period} is already finalized and locked.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = period });

    /// <summary>
    /// The export is refused because the SuisseTax validation failed; the attempt is kept in the export history.
    /// </summary>
    /// <param name="count">The number of errors.</param>
    /// <param name="first">The first error.</param>
    /// <returns>The violation.</returns>
    public static BusinessRuleViolationException ExportInvalid(int count, string first) =>
        new(ExportValidationFailed, string.Create(CultureInfo.InvariantCulture, $"SuisseTax export blocked: {count} validation error(s) ({first})."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count, ["first"] = first });

    /// <summary>
    /// Creates the refusal of an operation that needs a calculated return.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NotCalculated() =>
        new(ReturnNotCalculated, "The Swiss VAT return must be calculated first.");

    /// <summary>
    /// Creates the refusal of a return whose quadratura checks failed.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException QuadraturaBlocked() =>
        new(QuadraturaFailed, "The quadratura checks of the Swiss VAT return failed.");

    /// <summary>
    /// Creates the refusal of a return that has reverse-charge entries awaiting a decision.
    /// </summary>
    /// <param name="count">The number of entries awaiting a decision.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException EntriesPending(int count) =>
        new(BezugsteuerPending, "Confirm or exclude the detected reverse-charge entries first.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>
    /// Creates the refusal of a tax code that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TaxCodeMissing() =>
        new(TaxCodeNotFound, "The Swiss VAT tax code does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of an adjustment that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AdjustmentMissing() =>
        new(AdjustmentNotFound, "The input tax adjustment does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a change to an approved adjustment.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException Locked() =>
        new(AdjustmentLocked, "An approved input tax adjustment cannot be changed.");

    /// <summary>
    /// Creates a validation refusal on a field.
    /// </summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);
}
