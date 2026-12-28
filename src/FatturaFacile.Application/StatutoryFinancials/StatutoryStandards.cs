// <copyright file="StatutoryStandards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Picks the rules of an accounting standard.</summary>
public static class StatutoryStandards
{
    private static readonly IStatutoryStrategy Italy = new ItalianStatutoryStrategy();
    private static readonly IStatutoryStrategy Switzerland = new SwissStatutoryStrategy();

    /// <summary>Gets the rules of a standard.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>The strategy.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the standard is unknown.</exception>
    public static IStatutoryStrategy For(string standard) => standard switch
    {
        StatutoryVocabulary.ItOrdinary or StatutoryVocabulary.ItAbbreviated or StatutoryVocabulary.ItMicro => Italy,
        StatutoryVocabulary.ChCo or StatutoryVocabulary.ChFer => Switzerland,
        _ => throw StatutoryErrors.UnsupportedStandard(standard),
    };

    /// <summary>Gets the scheme of a standard.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>ord, abb or micro.</returns>
    public static string Scheme(string standard) => standard switch
    {
        StatutoryVocabulary.ItAbbreviated => "abb",
        StatutoryVocabulary.ItMicro => "micro",
        _ => "ord",
    };

    /// <summary>Gets the legal reference of a standard.</summary>
    /// <param name="standard">The standard.</param>
    /// <returns>The reference.</returns>
    public static string LegalReference(string standard) => standard switch
    {
        StatutoryVocabulary.ItOrdinary => "Art. 2424-2425 c.c.",
        StatutoryVocabulary.ItAbbreviated => "Art. 2435-bis c.c.",
        StatutoryVocabulary.ItMicro => "Art. 2435-ter c.c.",
        StatutoryVocabulary.ChCo => "CO Art. 957-963b",
        _ => "Swiss GAAP FER 1-31",
    };

    /// <summary>Gets the decimals of a rounding mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>0 or 2.</returns>
    public static int Scale(string mode) => string.Equals(mode, StatutoryVocabulary.IntegerUnits, StringComparison.Ordinal) ? 0 : 2;
}
