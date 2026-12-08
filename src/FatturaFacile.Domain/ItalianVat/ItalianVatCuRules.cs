// <copyright file="ItalianVatCuRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The checks of a certification before it is issued or exported.
/// </summary>
public static partial class ItalianVatCuRules
{
    /// <summary>The reason used when the register line carries none.</summary>
    public const string DefaultReason = "A";

    /// <summary>Gets the reason codes (causale) that can be issued.</summary>
    public static IReadOnlyList<string> Reasons { get; } =
        ["A", "B", "C", "D", "E", "G", "H", "I", "L", "L1", "M", "M1", "M2", "N", "O", "O1", "P", "Q", "R", "S", "T", "U", "V", "V1", "V2", "W", "X", "Y", "Z"];

    [GeneratedRegex(@"^([A-Z]{6}[0-9]{2}[A-Z][0-9]{2}[A-Z][0-9]{3}[A-Z]|[0-9]{11})$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaxCodeShape { get; }

    /// <summary>Validates a certification.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The issues, empty when the certification validates.</returns>
    public static IReadOnlyList<ItalianVatCuIssue> Validate(ItalianVatCuContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        List<ItalianVatCuIssue> issues = [];
        var taxCode = (content.Recipient.TaxCode ?? string.Empty).ToUpperInvariant();
        if (taxCode.Length == 0)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_tax_code_missing"));
        }
        else if (!TaxCodeShape.IsMatch(taxCode))
        {
            issues.Add(ItalianVatCuIssue.Of("cu_tax_code_invalid", ("tax_code", taxCode)));
        }

        if (!Reasons.Contains(content.ReasonCode, StringComparer.Ordinal))
        {
            issues.Add(ItalianVatCuIssue.Of("cu_reason_invalid", ("reason", content.ReasonCode)));
        }

        var figures = content.Figures;
        if (figures.Gross <= 0m)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_gross_not_positive"));
        }

        if (figures.Withheld > figures.Taxable)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_withheld_exceeds_taxable"));
        }

        if (figures.Taxable > figures.Gross)
        {
            issues.Add(ItalianVatCuIssue.Of("cu_taxable_exceeds_gross"));
        }

        if (string.IsNullOrWhiteSpace(content.Recipient.Name))
        {
            issues.Add(ItalianVatCuIssue.Of("cu_name_missing"));
        }

        return issues;
    }
}
