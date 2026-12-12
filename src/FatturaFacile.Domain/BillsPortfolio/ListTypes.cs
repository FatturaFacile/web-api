// <copyright file="ListTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The kinds of bank presentation lists and what they do with the effects (Laravel "PortfolioListType").
/// </summary>
public static class ListTypes
{
    /// <summary>Discount of bills: the net proceeds are credited at once.</summary>
    public const string Discount = "DISTINTA_SCONTO";

    /// <summary>Subject to collection (SBF): an advance is credited.</summary>
    public const string SubjectToCollection = "DISTINTA_SBF";

    /// <summary>After collection: nothing is credited until the maturity.</summary>
    public const string AfterCollection = "DISTINTA_DOPO_INCASSO";

    /// <summary>Deposit of cheques.</summary>
    public const string CheckDeposit = "DISTINTA_VERSAMENTO_ASSEGNI";

    /// <summary>Gets every list type.</summary>
    public static IReadOnlyList<string> All { get; } = [Discount, SubjectToCollection, AfterCollection, CheckDeposit];

    /// <summary>Gets the status an effect takes when a list of the type is presented.</summary>
    /// <param name="type">The list type.</param>
    /// <returns>The effect status.</returns>
    public static string EffectStatusOf(string type) => type switch
    {
        Discount => EffectStatuses.Discounted,
        SubjectToCollection => EffectStatuses.SubjectToCollection,
        AfterCollection => EffectStatuses.AfterCollection,
        _ => EffectStatuses.Deposited,
    };

    /// <summary>Tells whether the list draws on the castelletto of the bank.</summary>
    /// <param name="type">The list type.</param>
    /// <returns>True for the discount and SBF lists.</returns>
    public static bool UsesCastelletto(string type) =>
        string.Equals(type, Discount, StringComparison.Ordinal) || string.Equals(type, SubjectToCollection, StringComparison.Ordinal);

    /// <summary>Tells whether an instrument can go in a list: cheques in deposit lists, bills in discount or after collection lists.</summary>
    /// <param name="type">The list type.</param>
    /// <param name="effectType">The instrument.</param>
    /// <returns>True when accepted.</returns>
    public static bool Accepts(string type, string effectType)
    {
        ArgumentNullException.ThrowIfNull(effectType);
        var payable = string.Equals(effectType, EffectTypes.PayableBill, StringComparison.Ordinal);
        return type switch
        {
            CheckDeposit => EffectTypes.IsCheck(effectType),
            Discount or AfterCollection => !EffectTypes.IsCheck(effectType) && !payable,
            _ => !payable,
        };
    }

    /// <summary>Gets the prefix of the list numbers of the type.</summary>
    /// <param name="type">The list type.</param>
    /// <returns>DS, SB, DI or VA.</returns>
    public static string NumberPrefix(string type) => type switch
    {
        Discount => "DS",
        SubjectToCollection => "SB",
        AfterCollection => "DI",
        _ => "VA",
    };
}
