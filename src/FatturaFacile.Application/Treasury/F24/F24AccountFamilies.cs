// <copyright file="F24AccountFamilies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Tells which ledger account family the debit of a line is booked on.</summary>
public static partial class F24AccountFamilies
{
    [GeneratedRegex(@"^60\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VatCode { get; }

    [GeneratedRegex(@"^10\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WithholdingCode { get; }

    /// <summary>Gets the banking preference that names the account of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The name of the preference.</returns>
    public static string SettingOf(F24DelegationLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return "f24_" + FamilyOf(line) + "_account_code";
    }

    private static string FamilyOf(F24DelegationLine line) => (line.LineKind, line.Section) switch
    {
        (F24LineKinds.RavvedimentoInterest, _) => "interest_expense",
        (F24LineKinds.RavvedimentoPenalty, _) => "penalty_expense",
        (_, F24Sections.Inps or F24Sections.Inail) => "social_security_payable",
        (_, F24Sections.Imu) => "local_tax_payable",
        (_, F24Sections.Regioni) => "income_tax_payable",
        _ when VatCode.IsMatch(line.TaxCode) => "vat_payable",
        _ when WithholdingCode.IsMatch(line.TaxCode) => "withholding_payable",
        _ => "income_tax_payable",
    };
}
