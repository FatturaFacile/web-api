// <copyright file="RequisitionLineConsolidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Groups the requisition lines that describe the same item (Laravel "MatchingLineConsolidator"): the same catalog item,
/// description and unit of measure, split further by cost center and project so the allocations survive. A group keeps the
/// position of its first member; its quantity is the sum, its price the weighted average and its date the earliest one. Every
/// requisition line keeps its own traceability link.
/// </summary>
public static class RequisitionLineConsolidator
{
    /// <summary>
    /// Builds the document lines of a conversion.
    /// </summary>
    /// <param name="prepared">The lines to convert, in request order.</param>
    /// <param name="matching">Whether matching lines become one document line.</param>
    /// <returns>The document lines and the document line of each prepared line.</returns>
    public static ConsolidationResult Consolidate(IReadOnlyList<PreparedConversionLine> prepared, bool matching)
    {
        ArgumentNullException.ThrowIfNull(prepared);
        if (!matching)
        {
            return new ConsolidationResult(prepared, [.. Enumerable.Range(0, prepared.Count)]);
        }

        var groups = new List<List<int>>();
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < prepared.Count; index++)
        {
            var key = KeyOf(prepared[index]);
            if (positions.TryGetValue(key, out var position))
            {
                groups[position].Add(index);
                continue;
            }

            positions[key] = groups.Count;
            groups.Add([index]);
        }

        var documentIndexOf = new int[prepared.Count];
        var documentLines = new List<PreparedConversionLine>();
        foreach (var members in groups)
        {
            foreach (var member in members)
            {
                documentIndexOf[member] = documentLines.Count;
            }

            documentLines.Add(Merge(prepared, members));
        }

        return new ConsolidationResult(documentLines, documentIndexOf);
    }

    private static string KeyOf(PreparedConversionLine line) =>
        string.Join(
            '|',
            line.CatalogItemId?.ToString() ?? string.Empty,
            line.Description.Trim().ToLowerInvariant(),
            line.UnitOfMeasure.Trim().ToUpperInvariant(),
            line.CostCenterId?.ToString() ?? string.Empty,
            line.ProjectId?.ToString() ?? string.Empty);

    private static PreparedConversionLine Merge(IReadOnlyList<PreparedConversionLine> prepared, List<int> members)
    {
        var primary = prepared[members[0]];
        var quantity = members.Sum(m => prepared[m].Quantity);
        var value = members.Sum(m => decimal.Round(prepared[m].Quantity * prepared[m].EstimatedUnitPrice, 4, MidpointRounding.AwayFromZero));
        var earliest = members.Select(m => prepared[m].RequestedDeliveryDate).Where(d => d is not null).Min();
        return primary with
        {
            Quantity = quantity,
            EstimatedUnitPrice = decimal.Round(value / quantity, 4, MidpointRounding.AwayFromZero),
            RequestedDeliveryDate = earliest,
            SourceLineIds = [.. members.Select(m => prepared[m].RequisitionLineId)],
        };
    }
}
