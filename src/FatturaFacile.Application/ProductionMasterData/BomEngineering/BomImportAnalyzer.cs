// <copyright file="BomImportAnalyzer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Checks the rows of an import against the items and the structure of the company.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The revisions.</param>
/// <param name="writer">The cycle detection.</param>
public sealed class BomImportAnalyzer(IRepository<ManufacturingItem> items, IRepository<BillOfMaterials> boms, BomWriter writer)
{
    /// <summary>Checks the rows.</summary>
    /// <param name="productCode">The produced item code.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report and the lines of the valid rows.</returns>
    public Task<(BomImportReportDto Report, IReadOnlyList<BomComponentInput> Lines)> AnalyzeAsync(string productCode, IReadOnlyList<BomImportRowInput> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return AnalyzeCoreAsync(productCode, rows, cancellationToken);
    }

    private static decimal Quantity(string? text) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && value is > 0m and <= MasterDataRules.MaxAmount
            ? MasterDataRules.Round(value)
            : 0m;

    private static List<string> Errors(BomImportRowInput row, ManufacturingItem? item, ManufacturingItem? product, HashSet<Guid> seen)
    {
        var errors = new List<string>();
        if (item is null)
        {
            errors.Add("unknown_item");
        }

        if (Quantity(row.QuantityPer.Value) <= 0m)
        {
            errors.Add("invalid_quantity");
        }

        if (item is not null)
        {
            if (!string.IsNullOrEmpty(row.Uom.Value) && !string.Equals(row.Uom.Value, item.Uom, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("uom_mismatch");
            }

            if (!seen.Add(item.Id))
            {
                errors.Add("duplicate_item");
            }

            if (item.Id == product?.Id)
            {
                errors.Add("self_reference");
            }
        }

        return errors;
    }

    private async Task<(BomImportReportDto Report, IReadOnlyList<BomComponentInput> Lines)> AnalyzeCoreAsync(string productCode, IReadOnlyList<BomImportRowInput> rows, CancellationToken cancellationToken)
    {
        var codes = rows.Select(r => r.ItemCode.Value ?? string.Empty).Append(productCode).Distinct(StringComparer.Ordinal).ToList();
        var found = await items.ListAsync(i => codes.Contains(i.ItemCode), cancellationToken).ConfigureAwait(false);
        var byCode = found.GroupBy(i => i.ItemCode, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var product = byCode.GetValueOrDefault(productCode);
        var report = new List<BomImportRowDto>();
        var lines = new List<BomComponentInput>();
        var seen = new HashSet<Guid>();
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var code = row.ItemCode.Value ?? string.Empty;
            var item = byCode.GetValueOrDefault(code);
            var errors = Errors(row, item, product, seen);
            report.Add(new(index + 1, code, errors.Count == 0 ? "ok" : "error", errors));
            if (errors.Count == 0)
            {
                lines.Add(new()
                {
                    ComponentItemId = new(item!.Id),
                    QuantityPer = new(Quantity(row.QuantityPer.Value)),
                    ScrapPercentage = new(row.ScrapPercentage.Value ?? 0m),
                    YieldPercentage = new(row.YieldPercentage.Value ?? 100m),
                    FixedScrapQuantity = new(row.FixedScrapQuantity.Value ?? 0m),
                    OperationSequence = new(row.OperationSequence.Value),
                    Notes = new(row.Notes.Value),
                });
            }
        }

        if (product is not null && lines.Count > 0)
        {
            await MarkCyclesAsync(product.Id, found, report, lines, cancellationToken).ConfigureAwait(false);
        }

        var invalid = report.Count(r => r.Errors.Count > 0);
        var valid = product is not null && invalid == 0 && rows.Count > 0;
        return (new(valid, product?.Id, report, new(rows.Count, rows.Count - invalid, invalid)), lines);
    }

    private async Task MarkCyclesAsync(Guid productId, IReadOnlyList<ManufacturingItem> found, List<BomImportRowDto> report, List<BomComponentInput> lines, CancellationToken cancellationToken)
    {
        // The stored lines of the newest draft of the product are the ones the import would replace.
        var drafts = await boms.ListAsync(b => b.ItemId == productId && b.Status == ManufacturingVocabulary.Draft, cancellationToken).ConfigureAwait(false);
        var replaced = drafts.OrderByDescending(b => b.Version).Select(b => (Guid?)b.Id).FirstOrDefault();
        while (await writer.FindCycleStartAsync(productId, replaced, [.. lines.Select(l => l.ComponentItemId.Value!.Value)], cancellationToken).ConfigureAwait(false) is { } culprit)
        {
            var codes = found.Where(i => i.Id == culprit).Select(i => i.ItemCode).ToHashSet(StringComparer.Ordinal);
            for (var index = 0; index < report.Count; index++)
            {
                if (report[index].Errors.Count == 0 && codes.Contains(report[index].ItemCode))
                {
                    report[index] = report[index] with { Status = "error", Errors = ["circular_reference"] };
                }
            }

            _ = lines.RemoveAll(l => l.ComponentItemId.Value == culprit);
        }
    }
}
