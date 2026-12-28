// <copyright file="BulkQualityCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The normalizers and integrity checks of the data quality engine.</summary>
public static class BulkQualityCatalog
{
    /// <summary>The severity that rejects a row.</summary>
    public const string Error = "error";

    /// <summary>The severity that only warns.</summary>
    public const string Warning = "warning";

    /// <summary>Gets the normalizers with the field types they apply to.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<BulkFieldType>> Normalizers { get; } = new Dictionary<string, IReadOnlyList<BulkFieldType>>(StringComparer.Ordinal)
    {
        ["trim"] = [BulkFieldType.Text, BulkFieldType.Email, BulkFieldType.Iban, BulkFieldType.Vat, BulkFieldType.FiscalCode, BulkFieldType.Phone, BulkFieldType.PostalCode, BulkFieldType.Lookup, BulkFieldType.Choice],
        ["collapse_spaces"] = [BulkFieldType.Text],
        ["title_case_names"] = [BulkFieldType.Text],
        ["uppercase_codes"] = [BulkFieldType.Text],
        ["lowercase_email"] = [BulkFieldType.Email],
        ["iban"] = [BulkFieldType.Iban],
        ["vat"] = [BulkFieldType.Vat],
        ["fiscal_code"] = [BulkFieldType.FiscalCode],
        ["phone"] = [BulkFieldType.Phone],
        ["postal_code"] = [BulkFieldType.PostalCode],
    };

    /// <summary>Gets the default severity of a check.</summary>
    /// <param name="code">The check code.</param>
    /// <returns>The severity.</returns>
    public static string Severity(string code) => string.Equals(code, "invalid_iban", StringComparison.Ordinal) || string.Equals(code, "orphan_reference", StringComparison.Ordinal) ? Error : Warning;
}
