// <copyright file="DssCommercial.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The commercial figures of a period.</summary>
/// <param name="Sales">The posted invoices.</param>
/// <param name="Lines">Their lines.</param>
public sealed record DssCommercial(IReadOnlyList<DssSale> Sales, IReadOnlyList<DssSaleLine> Lines)
{
    /// <summary>Gets the revenue per customer.</summary>
    public IReadOnlyDictionary<Guid, decimal> Customers => Sales.GroupBy(s => s.CounterpartyId).ToDictionary(g => g.Key, g => g.Sum(s => s.Net));

    /// <summary>Gets the invoiced quantity.</summary>
    public decimal Units => Lines.Sum(l => l.Quantity);
}
