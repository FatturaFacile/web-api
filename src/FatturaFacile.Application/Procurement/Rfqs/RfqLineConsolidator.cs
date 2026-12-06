// <copyright file="RfqLineConsolidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Turns quotable requisition lines into RFQ line inputs, one per line or one per group of matching items (Laravel
/// "CreateRfqFromRequisitionsHandler" and "MatchingLineConsolidator").
/// </summary>
public static class RfqLineConsolidator
{
    /// <summary>
    /// Builds the RFQ lines.
    /// </summary>
    /// <param name="lines">The quotable requisition lines.</param>
    /// <param name="consolidate">Whether lines with the same SKU, description and unit of measure merge into one.</param>
    /// <returns>The RFQ lines, and the quantity to book on the requisition lines of the merged groups.</returns>
    public static RfqConsolidation Build(IReadOnlyList<QuotableLine> lines, bool consolidate)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return consolidate ? Merge(lines) : new RfqConsolidation([.. lines.Select(Single)], new Dictionary<Guid, decimal>());
    }

    private static string KeyOf(QuotableLine line) =>
        string.Join(
            '|',
            (line.InternalSku ?? string.Empty).Trim().ToLowerInvariant(),
            line.Description.Trim().ToLowerInvariant(),
            line.Uom.Trim().ToUpperInvariant());

    private static decimal? TargetOf(QuotableLine line) => line.EstimatedUnitPrice > 0m ? line.EstimatedUnitPrice : null;

    private static RfqLineInput Single(QuotableLine line) => new()
    {
        SourceRequisitionLineId = line.Id,
        InternalSku = line.InternalSku,
        CustomItemCode = line.InternalSku,
        Description = line.Description,
        TechnicalSpecifications = "Source PR: " + line.RequisitionNumber,
        Quantity = line.RemainingQuantity,
        Uom = line.Uom,
        TargetUnitPrice = TargetOf(line),
        RequestedDeliveryDate = line.RequiredByDate,
    };

    private static RfqConsolidation Merge(IReadOnlyList<QuotableLine> lines)
    {
        var groups = new List<List<QuotableLine>>();
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var key = KeyOf(line);
            if (positions.TryGetValue(key, out var position))
            {
                groups[position].Add(line);
                continue;
            }

            positions[key] = groups.Count;
            groups.Add([line]);
        }

        var extraLocks = new Dictionary<Guid, decimal>();
        var inputs = new List<RfqLineInput>();
        foreach (var members in groups)
        {
            if (members.Count == 1)
            {
                inputs.Add(Single(members[0]) with { TechnicalSpecifications = null });
                continue;
            }

            foreach (var member in members)
            {
                extraLocks[member.Id] = member.RemainingQuantity;
            }

            inputs.Add(Combine(members));
        }

        return new RfqConsolidation(inputs, extraLocks);
    }

    private static RfqLineInput Combine(List<QuotableLine> members)
    {
        var primary = members[0];
        var references = members.Select(m => "PR " + m.RequisitionNumber).Distinct(StringComparer.Ordinal);
        return new RfqLineInput
        {
            InternalSku = primary.InternalSku,
            CustomItemCode = primary.InternalSku,
            Description = primary.Description,
            TechnicalSpecifications = "Consolidated from: " + string.Join(", ", references),
            Quantity = members.Sum(m => m.RemainingQuantity),
            Uom = primary.Uom,
            TargetUnitPrice = TargetOf(primary),
            RequestedDeliveryDate = members.Select(m => m.RequiredByDate).Where(d => d is not null).Min(),
        };
    }
}
