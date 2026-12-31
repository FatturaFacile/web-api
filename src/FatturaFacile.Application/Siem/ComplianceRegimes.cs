// <copyright file="ComplianceRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The supported jurisdictions.</summary>
public static class ComplianceRegimes
{
    /// <summary>Gets the Italian Garante regime.</summary>
    public static ComplianceRegime Italy { get; } = new("IT", "Garante Privacy - Provvedimento 27/11/2008; GDPR Art. 32", 6, CoversPersonalDataJournal: false);

    /// <summary>Gets the Swiss nLPD regime.</summary>
    public static ComplianceRegime Switzerland { get; } = new("CH", "nLPD (RS 235.1) - OFDo Art. 4 (RS 235.11); IFPDT", 12, CoversPersonalDataJournal: true);

    /// <summary>Gets the jurisdictions.</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = ["IT", "CH"];

    /// <summary>The regime of a validated jurisdiction.</summary>
    /// <param name="jurisdiction">"IT" or "CH".</param>
    /// <returns>The regime.</returns>
    public static ComplianceRegime For(string jurisdiction) => string.Equals(jurisdiction, "IT", StringComparison.Ordinal) ? Italy : Switzerland;
}
