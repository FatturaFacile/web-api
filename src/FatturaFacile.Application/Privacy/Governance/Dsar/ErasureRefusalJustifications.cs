// <copyright file="ErasureRefusalJustifications.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The legal justification of a partly refused erasure, by the country of the tenant (Laravel "SwissNlpdErasureStrategy",
/// "ItalianGdprErasureStrategy" and "DualCrossBorderErasureStrategy").
/// </summary>
public static class ErasureRefusalJustifications
{
    /// <summary>
    /// Builds the justification.
    /// </summary>
    /// <param name="country">The country of the tenant ("CH", "IT" or another, which gets both texts).</param>
    /// <param name="report">The protected records.</param>
    /// <returns>The justification.</returns>
    public static string For(string? country, FiscalLockReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var ends = report.RetentionEndsAt?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) ?? "the statutory period";
        var swiss = "Erasure partially refused under Art. 32(2)(a) nLPD in conjunction with Art. 958f CO: accounting books, vouchers and business correspondence must be kept for ten years. The protected records can be erased after " + ends + ".";
        var italian = "Erasure partially refused under Art. 17(3)(b) GDPR in conjunction with Art. 2220 c.c. (and DPR 600/1973): accounting records and invoices must be kept for ten years. The protected records can be erased after " + ends + ".";
        return (country ?? string.Empty).ToUpperInvariant() switch
        {
            "CH" => swiss,
            "IT" => italian,
            _ => italian + " " + swiss,
        };
    }
}
