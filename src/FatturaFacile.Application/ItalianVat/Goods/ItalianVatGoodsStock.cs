// <copyright file="ItalianVatGoodsStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// The arithmetic of the goods held for third parties: receipts add, every other movement takes away.
/// </summary>
public static class ItalianVatGoodsStock
{
    /// <summary>Gets the sign of a movement type.</summary>
    /// <param name="movementType">The movement type.</param>
    /// <returns>1 for goods that enter the custody, otherwise -1.</returns>
    public static decimal SignOf(string movementType) =>
        string.Equals(movementType, ItalianVatVocabulary.MovementReceived, StringComparison.Ordinal) ? 1m : -1m;

    /// <summary>Computes the balances, in the order the goods first appear.</summary>
    /// <param name="movements">The movements.</param>
    /// <returns>The balances.</returns>
    public static IReadOnlyList<ItalianVatGoodsBalanceDto> Balances(IEnumerable<ItalianVatGoodsMovement> movements) =>
    [
        .. movements
            .OrderBy(m => m.MovementDate)
            .ThenBy(m => m.ProtocolNumber)
            .GroupBy(m => (m.ContactId, m.Description, m.Unit))
            .Select(g => new ItalianVatGoodsBalanceDto(
                g.Key.ContactId,
                g.Key.Description,
                g.Key.Unit,
                ItalianVatMoney.Round2(g.Sum(m => SignOf(m.MovementType) * m.Quantity)),
                ItalianVatMoney.Round2(g.Sum(m => SignOf(m.MovementType) * m.Value)))),
    ];
}
