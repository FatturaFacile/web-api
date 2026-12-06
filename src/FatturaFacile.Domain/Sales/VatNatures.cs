// <copyright file="VatNatures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The VAT nature codes of the FatturaPA schema v1.2.3 (NaturaType; Laravel "NaturaIva"). The parent codes N2, N3 and N6
/// are still in the schema, which marks them as no longer valid since 1 January 2021: only <see cref="Issuable"/> codes can
/// be requested on a new document.
/// </summary>
public static class VatNatures
{
    private static readonly string[] Retired = ["N2", "N3", "N6"];

    /// <summary>
    /// Gets every code of the schema.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "N1", "N2", "N2.1", "N2.2", "N3", "N3.1", "N3.2", "N3.3", "N3.4", "N3.5", "N3.6", "N4", "N5", "N6", "N6.1", "N6.2", "N6.3", "N6.4", "N6.5", "N6.6", "N6.7", "N6.8", "N6.9", "N7",
    ];

    /// <summary>
    /// Gets the codes a new document may use.
    /// </summary>
    public static IReadOnlyList<string> Issuable { get; } = [.. All.Where(code => !Retired.Contains(code, StringComparer.Ordinal))];

    /// <summary>
    /// Determines whether a code can be used on a new document.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when the code is issuable.</returns>
    public static bool IsIssuable(string? code) => code is not null && Issuable.Contains(code, StringComparer.Ordinal);
}
