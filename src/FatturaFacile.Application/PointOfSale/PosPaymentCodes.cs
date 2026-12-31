// <copyright file="PosPaymentCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The SDI payment code of the tender that paid most of a sale.</summary>
public static class PosPaymentCodes
{
    /// <summary>Gets the code: MP01 cash, MP08 card (also TWINT), MP05 for the rest.</summary>
    /// <param name="tenders">The tender types and amounts.</param>
    /// <returns>The code.</returns>
    public static string Of(IEnumerable<(string TenderType, decimal Amount)> tenders)
    {
        var main = tenders.GroupBy(t => t.TenderType, StringComparer.Ordinal).OrderByDescending(g => g.Sum(t => t.Amount)).FirstOrDefault()?.Key;
        return main switch
        {
            PosTenderTypes.Cash => "MP01",
            PosTenderTypes.CardEft or PosTenderTypes.Twint => "MP08",
            _ => "MP05",
        };
    }
}
