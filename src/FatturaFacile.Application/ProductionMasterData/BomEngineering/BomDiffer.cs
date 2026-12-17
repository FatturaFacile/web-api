// <copyright file="BomDiffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Compares two revisions line by line.</summary>
/// <param name="items">The items.</param>
/// <param name="exploder">The line reader.</param>
public sealed class BomDiffer(IRepository<ManufacturingItem> items, BomExploder exploder)
{
    /// <summary>Compares two revisions.</summary>
    /// <param name="from">The first revision.</param>
    /// <param name="to">The second revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The difference.</returns>
    public Task<BomRevisionDiffDto> CompareAsync(BillOfMaterials from, BillOfMaterials to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return CompareCoreAsync(from, to, cancellationToken);
    }

    private static Dictionary<string, BomDiffValueDto> Changes(BomDiffLineDto before, BomDiffLineDto after)
    {
        var changes = new Dictionary<string, BomDiffValueDto>(StringComparer.Ordinal);
        Add("quantity_per", before.QuantityPer, after.QuantityPer);
        Add("scrap_percentage", before.ScrapPercentage, after.ScrapPercentage);
        Add("yield_percentage", before.YieldPercentage, after.YieldPercentage);
        Add("fixed_scrap_quantity", before.FixedScrapQuantity, after.FixedScrapQuantity);
        Add("is_phantom", before.IsPhantom, after.IsPhantom);
        Add("issue_method", before.IssueMethod, after.IssueMethod);
        Add("operation_sequence", before.OperationSequence, after.OperationSequence);
        Add("sequence", before.Sequence, after.Sequence);
        return changes;

        void Add(string field, object? old, object? value)
        {
            if (!Equals(old, value))
            {
                changes[field] = new(old, value);
            }
        }
    }

    private async Task<List<BomDiffLineDto>> LinesAsync(Guid bomId, CancellationToken cancellationToken)
    {
        var rows = new List<BomDiffLineDto>();
        foreach (var line in await exploder.ListLinesAsync(bomId, cancellationToken).ConfigureAwait(false))
        {
            var item = await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false);
            rows.Add(new()
            {
                ComponentItemId = line.ComponentItemId,
                ComponentItemCode = item?.ItemCode ?? string.Empty,
                QuantityPer = line.QuantityPer,
                ScrapPercentage = line.ScrapPercentage,
                YieldPercentage = line.YieldPercentage,
                FixedScrapQuantity = line.FixedScrapQuantity,
                IsPhantom = line.IsPhantom,
                IssueMethod = line.IssueMethod,
                OperationSequence = line.OperationSequence,
                Sequence = line.Sequence,
            });
        }

        return rows;
    }

    private async Task<BomRevisionDiffDto> CompareCoreAsync(BillOfMaterials from, BillOfMaterials to, CancellationToken cancellationToken)
    {
        var before = (await LinesAsync(from.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.ComponentItemId);
        var after = (await LinesAsync(to.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.ComponentItemId);
        var added = after.Values.Where(l => !before.ContainsKey(l.ComponentItemId)).ToList();
        var removed = before.Values.Where(l => !after.ContainsKey(l.ComponentItemId)).ToList();
        var common = after.Values.Where(l => before.ContainsKey(l.ComponentItemId)).ToList();
        var modified = common
            .Select(l => new BomDiffChangeDto(l.ComponentItemId, l.ComponentItemCode, Changes(before[l.ComponentItemId], l)))
            .Where(c => c.Changes.Count > 0)
            .ToList();
        return new(from.Id, to.Id, from.Revision, to.Revision, added, removed, modified, new(added.Count, removed.Count, modified.Count, common.Count - modified.Count));
    }
}
