// <copyright file="AdrLineAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Turns product rows into classified ADR lines.</summary>
/// <param name="profiles">The product profiles.</param>
/// <param name="catalog">The UN catalogue.</param>
public sealed class AdrLineAssembler(IRepository<ProductDangerousProfile> profiles, IRepository<AdrUnCatalogEntry> catalog)
{
    /// <summary>Classifies rows; goods that are not dangerous are left out.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, and the dangerous products without a UN entry.</returns>
    public Task<(IReadOnlyList<AdrLine> Lines, IReadOnlyList<Guid> Unclassified)> AssembleAsync(IReadOnlyList<AdrLoadRow> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return AssembleCoreAsync(rows, cancellationToken);
    }

    private static AdrLine Line(AdrLoadRow row, int index, ProductDangerousProfile profile, AdrUnCatalogEntry entry)
    {
        var (perUnit, contentUnit) = AdrCodes.ResolveUnit(row.Unit)
            ?? (profile.ContentPerUnit is > 0m ? (profile.ContentPerUnit.Value, profile.ContentUnit ?? entry.QuantityBasis) : (1m, entry.QuantityBasis));
        return new AdrLine
        {
            Key = row.Key ?? string.Create(CultureInfo.InvariantCulture, $"{row.ProductId}#{index}"),
            ProductId = row.ProductId,
            Label = string.IsNullOrEmpty(row.Description) ? entry.ProperShippingNameEn : row.Description,
            UnNumber = entry.UnNumber,
            HazardClass = entry.HazardClass,
            Labels = [.. entry.Labels],
            PackingGroup = entry.PackingGroup,
            ClassificationCode = entry.ClassificationCode,
            TransportCategory = entry.TransportCategory,
            TunnelCode = AdrCodes.NormalizeTunnel(entry.TunnelRestrictionCode),
            Basis = entry.QuantityBasis,
            Quantity = row.Quantity,
            ContentPerUnit = perUnit,
            ContentUnit = contentUnit,
            DensityKgL = profile.DensityKgL,
            IsLimitedQuantity = profile.IsLimitedQuantity,
            IsExceptedQuantity = profile.IsExceptedQuantity,
            EnvironmentallyHazardous = entry.EnvironmentalHazard,
            NetExplosiveMassKg = profile.NetExplosiveMassKg,
            ProperShippingNames = Names(entry.ProperShippingNameIt, entry.ProperShippingNameDe, entry.ProperShippingNameFr, entry.ProperShippingNameEn),
            TechnicalNames = Names(profile.CustomTechnicalNameIt, profile.CustomTechnicalNameDe, profile.CustomTechnicalNameFr, profile.CustomTechnicalNameEn),
        };
    }

    private static Dictionary<string, string> Names(string? it, string? de, string? fr, string? en) =>
        new[] { ("it", it), ("de", de), ("fr", fr), ("en", en) }
            .Where(n => !string.IsNullOrEmpty(n.Item2))
            .ToDictionary(n => n.Item1, n => n.Item2!, StringComparer.Ordinal);

    private async Task<(IReadOnlyList<AdrLine> Lines, IReadOnlyList<Guid> Unclassified)> AssembleCoreAsync(IReadOnlyList<AdrLoadRow> rows, CancellationToken cancellationToken)
    {
        var productIds = rows.Select(r => r.ProductId).Distinct().ToList();
        var found = productIds.Count == 0
            ? []
            : await profiles.ListAsync(p => productIds.Contains(p.ProductId) && p.IsDangerousGood, cancellationToken).ConfigureAwait(false);
        var byProduct = found.DistinctBy(p => p.ProductId).ToDictionary(p => p.ProductId);
        var entryIds = found.Where(p => p.AdrUnCatalogId is not null).Select(p => p.AdrUnCatalogId!.Value).Distinct().ToList();
        var entries = entryIds.Count == 0
            ? []
            : (await catalog.ListAsync(e => entryIds.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);

        var lines = new List<AdrLine>();
        var unclassified = new List<Guid>();
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            if (!byProduct.TryGetValue(row.ProductId, out var profile))
            {
                continue;
            }

            if (profile.AdrUnCatalogId is not { } entryId || !entries.TryGetValue(entryId, out var entry))
            {
                unclassified.Add(row.ProductId);
                continue;
            }

            lines.Add(Line(row, index, profile, entry));
        }

        return (lines, [.. unclassified.Distinct()]);
    }
}
