// <copyright file="ClmGoverningLaws.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The governing laws of a CLM contract.
/// </summary>
public static class ClmGoverningLaws
{
    /// <summary>The value "CH_OR".</summary>
    public const string SwissCo = "CH_OR";

    /// <summary>The value "IT_CC".</summary>
    public const string ItalianCivilCode = "IT_CC";

    /// <summary>The value "OTHER".</summary>
    public const string Other = "OTHER";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [SwissCo, ItalianCivilCode, Other];

    /// <summary>Gets the e-signature jurisdiction of a governing law: Swiss law uses ZertES, every other law eIDAS.</summary>
    /// <param name="governingLaw">The governing law.</param>
    /// <returns>The jurisdiction.</returns>
    public static string SignatureJurisdiction(string governingLaw) =>
        string.Equals(governingLaw, SwissCo, StringComparison.Ordinal) ? ClmSignatureJurisdictions.ZertEs : ClmSignatureJurisdictions.Eidas;
}
