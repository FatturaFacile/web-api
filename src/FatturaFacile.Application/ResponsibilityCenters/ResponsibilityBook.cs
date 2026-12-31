// <copyright file="ResponsibilityBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The centers with the postings and transfers of a period.</summary>
/// <param name="Centers">The centers by code.</param>
/// <param name="Tree">The hierarchy.</param>
/// <param name="Postings">The ledger postings.</param>
/// <param name="Transfers">The transfers.</param>
public sealed record ResponsibilityBook(
    IReadOnlyList<ResponsibilityCenter> Centers,
    IReadOnlyDictionary<Guid, HierarchyNode> Tree,
    IReadOnlyList<LedgerAmount> Postings,
    IReadOnlyList<InternalTransfer> Transfers)
{
    /// <summary>Computes the figures of a center with its descendants.</summary>
    /// <param name="center">The center.</param>
    /// <returns>The figures.</returns>
    public ScorecardDto Scorecard(ResponsibilityCenter center)
    {
        ArgumentNullException.ThrowIfNull(center);
        var ids = CenterHierarchy.DescendantIds(Tree, center.Id).Append(center.Id).ToHashSet();
        return ScorecardCalculator.Compute(center.CenterType, [.. Centers.Where(c => ids.Contains(c.Id))], Postings, Transfers);
    }
}
