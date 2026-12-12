// <copyright file="F24TaxCodeCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The codes the F24 workspace offers (Laravel "TreasuryBankingReferenceSeeder"): a code not listed is refused in the erario, regioni and
/// imu sections until it is added here after checking the tables of the Agenzia delle Entrate.
/// </summary>
public static class F24TaxCodeCatalog
{
    private const string Month = "month";
    private const string Year = "year";

    /// <summary>Gets the codes, by section and code.</summary>
    public static IReadOnlyList<F24TaxCode> All { get; } = [.. Build().OrderBy(c => c.Section, StringComparer.Ordinal).ThenBy(c => c.Code, StringComparer.Ordinal)];

    /// <summary>Finds a code of a section.</summary>
    /// <param name="section">The section.</param>
    /// <param name="code">The code.</param>
    /// <returns>The code, or <see langword="null"/> when unknown.</returns>
    public static F24TaxCode? Find(string section, string code) =>
        All.FirstOrDefault(c => string.Equals(c.Section, section, StringComparison.Ordinal) && string.Equals(c.Code, code, StringComparison.Ordinal));

    private static IEnumerable<F24TaxCode> Build()
    {
        string[] erario =
        [
            "1668", "2001", "2002", "2003", "4001", "4033", "4034",
            "6001", "6002", "6003", "6004", "6005", "6006", "6007", "6008", "6009", "6010", "6011", "6012",
            "6013", "6031", "6032", "6033", "6034", "6099",
        ];
        return Of(F24Sections.Erario, Month, "1001", "1038", "1040")
            .Concat(Of(F24Sections.Erario, Year, erario))
            .Concat(Of(F24Sections.Regioni, Year, "3800", "3801", "3802", "3812", "3813", "3843", "3844"))
            .Concat(Of(F24Sections.Imu, Year, "3912", "3913", "3914", "3916", "3918", "3925", "3930"))
            .Concat(Of(F24Sections.Inps, Month, "DM10", "CXX"));
    }

    private static IEnumerable<F24TaxCode> Of(string section, string period, params string[] codes) =>
        codes.Select(code => new F24TaxCode(section, code, $"treasury.f24.code.{section}.{code}", RequiresInstallment: false, period));
}
