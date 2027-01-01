// <copyright file="CrmBoardReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Reads the totals of board columns.</summary>
public static class CrmBoardReader
{
    /// <summary>Totals deals.</summary>
    /// <param name="deals">The deals.</param>
    /// <returns>Count, amount and weighted amount.</returns>
    public static CrmColumnTotalsDto Totals(IReadOnlyCollection<CrmOpportunity> deals)
    {
        ArgumentNullException.ThrowIfNull(deals);
        return new CrmColumnTotalsDto
        {
            Count = deals.Count,
            Amount = CrmText.Money(deals.Sum(d => d.Amount)),
            WeightedAmount = CrmText.Money(deals.Sum(d => CrmText.Weighted(d.Amount, d.Probability))),
        };
    }
}
