// <copyright file="TaxEngineErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The business errors of the tax engine.</summary>
public static class TaxEngineErrors
{
    /// <summary>An amount is not valid.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvalidAmount() => new("tax_engine_invalid_amount", "An amount is not valid.");

    /// <summary>No rule of the decision matrix matches this supply.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoRuleMatched() => new("tax_engine_no_rule_matched", "No rule of the decision matrix matches this supply.");

    /// <summary>The decision matrix has no active rule.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException DecisionMatrixEmpty() => new("tax_engine_decision_matrix_empty", "The decision matrix has no active rule.");

    /// <summary>The VAT code does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException VatCodeNotFound() => new("tax_engine_vat_code_not_found", "The VAT code does not exist.", parameters: null);

    /// <summary>The rule has a fixed rate but no VAT code.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RuleWithoutVatCode() => new("tax_engine_rule_without_vat_code", "The rule has a fixed rate but no VAT code.");

    /// <summary>There is no VAT code for the country and category.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NoVatCodeForCountry() => new("tax_engine_no_vat_code_for_country", "There is no VAT code for the country and category.", parameters: null);

    /// <summary>No rate is valid on a day of the service period.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoRateForDate() => new("tax_engine_no_rate_for_date", "No rate is valid on a day of the service period.");

    /// <summary>No euro reference rate is available on the date or in the week before.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ExchangeRateMissing() => new("tax_engine_exchange_rate_missing", "No euro reference rate is available on the date or in the week before.");

    /// <summary>A submitted return cannot be compiled again.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ReturnLocked() => new("tax_engine_return_locked", "A submitted return cannot be compiled again.");

    /// <summary>The return was not found.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ReturnNotFound() => new("tax_engine_return_not_found", "The return was not found.", parameters: null);

    /// <summary>The return has no lines to export: compile it first.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ReturnNotReady() => new("tax_engine_return_not_ready", "The return has no lines to export: compile it first.");

    /// <summary>The return must be exported before it is marked as submitted.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ReturnNotExported() => new("tax_engine_return_not_exported", "The return must be exported before it is marked as submitted.");

    /// <summary>The return has no exported XML file.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException XmlNotExported() => new("tax_engine_xml_not_exported", "The return has no exported XML file.", parameters: null);

    /// <summary>The VAT identification number of the company is missing.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException IdentificationNumberMissing() => new("tax_engine_identification_number_missing", "The VAT identification number of the company is missing.");

    /// <summary>The seller and the destination are in the same country.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NotCrossBorder() => new("tax_engine_not_cross_border", "The seller and the destination are in the same country: the line is not a cross-border supply.");

    /// <summary>The rate interval was not found.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException IntervalNotFound() => new("tax_engine_interval_not_found", "The rate interval was not found.", parameters: null);

    /// <summary>The interval overlaps another interval of the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException IntervalOverlap() => new("tax_engine_interval_overlap", "The interval overlaps an existing interval of the code.");

    /// <summary>A shared reference rate cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException GlobalReferenceReadOnly() => new("tax_engine_global_reference_read_only", "The global reference rates are read-only: change the copy of the company.", parameters: null);

    /// <summary>The XML does not match the schema.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException OssXmlInvalid() => new("tax_engine_oss_xml_invalid", "The XML does not match the schema.");
}
