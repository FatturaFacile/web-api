// <copyright file="WithholdingF24Codes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// The F24 tax codes (codici tributo) a withholding is paid with. The income tax withheld on an individual or a company (types RT01
/// and RT02 of the invoice) is paid with the code 1040; the contributions withheld (INPS, ENASARCO, ENPAM, other) are paid to their
/// fund and have no F24 tax code.
/// </summary>
public static class WithholdingF24Codes
{
    /// <summary>
    /// The F24 tax code of the withholding on the income of autonomous workers and professionals.
    /// </summary>
    public const string AutonomousWork = "1040";

    private const string IndividualType = "RT01";
    private const string CompanyType = "RT02";

    /// <summary>
    /// Finds the F24 tax code of a withholding.
    /// </summary>
    /// <param name="withholdingType">The type of the withholding (such as "RT01").</param>
    /// <returns>The tax code, or <see langword="null"/> when the withholding is not paid with the F24 form.</returns>
    public static string? For(string? withholdingType) =>
        string.Equals(withholdingType, IndividualType, StringComparison.OrdinalIgnoreCase)
        || string.Equals(withholdingType, CompanyType, StringComparison.OrdinalIgnoreCase)
            ? AutonomousWork
            : null;
}
