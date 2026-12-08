// <copyright file="ItalianVatCuRefusals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// The refusals of the Certificazione Unica and of the F24 payments.
/// </summary>
public static class ItalianVatCuRefusals
{
    /// <summary>Unknown certification.</summary>
    public const string CertificationNotFound = ItalianVatRefusals.CodePrefix + "cu_not_found";

    /// <summary>No certification of the year.</summary>
    public const string NothingToIssue = ItalianVatRefusals.CodePrefix + "cu_nothing_to_issue";

    /// <summary>Some certifications do not validate.</summary>
    public const string ValidationFailed = ItalianVatRefusals.CodePrefix + "cu_validation_failed";

    /// <summary>The telematic file cannot be produced.</summary>
    public const string ExportInvalid = ItalianVatRefusals.CodePrefix + "cu_export_invalid";

    /// <summary>Unknown F24 payment.</summary>
    public const string F24NotFound = ItalianVatRefusals.CodePrefix + "f24_not_found";

    /// <summary>Creates the refusal of an unknown certification.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CertificationMissing() => new(CertificationNotFound, "The certification does not exist.", parameters: null);

    /// <summary>Creates the refusal of an empty year.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EmptyYear(int year) => new(
        NothingToIssue,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"There are no certifications to issue for {year}."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year });

    /// <summary>Creates the refusal of certifications that do not validate.</summary>
    /// <param name="count">How many do not validate.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NotValid(int count) => new(
        ValidationFailed,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{count} certifications do not validate."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>Creates the refusal of a file that does not validate.</summary>
    /// <param name="count">The number of errors.</param>
    /// <param name="first">The code of the first error.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException FileInvalid(int count, string first) => new(
        ExportInvalid,
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The CU file cannot be produced: {count} errors, the first is {first}."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count, ["first"] = first });

    /// <summary>Creates the refusal of an unknown F24 payment.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException F24Missing() => new(F24NotFound, "The F24 payment does not exist.", parameters: null);
}
