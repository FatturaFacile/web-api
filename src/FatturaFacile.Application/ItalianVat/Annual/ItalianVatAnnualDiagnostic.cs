// <copyright file="ItalianVatAnnualDiagnostic.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Why a year does not reconcile, as a stable code that clients translate.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Params">The parameters of the code.</param>
public sealed record ItalianVatAnnualDiagnostic(string Code, IReadOnlyDictionary<string, object> Params)
{
    /// <summary>Settlements of the year are not posted yet.</summary>
    public const string SettlementsNotPosted = "settlements_not_posted";

    /// <summary>Months of the year have no final settlement.</summary>
    public const string PeriodsMissing = "periods_missing";

    /// <summary>Purchases use the pro-rata but the percentage is not definitive.</summary>
    public const string ProRataNotDefinitive = "pro_rata_not_definitive";

    /// <summary>The Erario c/IVA account differs from the settlements.</summary>
    public const string LedgerDifference = "ledger_difference";

    /// <summary>Creates a diagnostic with one parameter.</summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The parameter name.</param>
    /// <param name="value">The parameter value.</param>
    /// <returns>The diagnostic.</returns>
    public static ItalianVatAnnualDiagnostic Of(string code, string name, object value) =>
        new(code, new Dictionary<string, object>(StringComparer.Ordinal) { [name] = value });
}
