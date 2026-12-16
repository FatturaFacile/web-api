// <copyright file="BomReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>The items a bill of materials form refers to.</summary>
/// <param name="items">The items.</param>
public sealed class BomReferences(IRepository<ManufacturingItem> items)
{
    /// <summary>Checks that the produced item and the line items exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="itemId">The produced item.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CheckAsync(ICollection<ValidationFailure> failures, Guid? itemId, IReadOnlyList<BomComponentInput>? lines, CancellationToken cancellationToken)
    {
        var rows = lines ?? [];
        var wanted = rows.Select(l => l.ComponentItemId.Value ?? Guid.Empty)
            .Concat(rows.SelectMany(Substitutes))
            .Append(itemId ?? Guid.Empty)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();
        var found = (await items.ListAsync(i => wanted.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        if (itemId is { } produced && !found.Contains(produced))
        {
            MasterDataRules.Invalid(failures, "mfg_item_id");
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = $"components.{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}.";
            if (rows[index].ComponentItemId.Value is { } component && !found.Contains(component))
            {
                MasterDataRules.Invalid(failures, prefix + "component_item_id");
            }

            if (Substitutes(rows[index]).Any(id => !found.Contains(id)))
            {
                MasterDataRules.Invalid(failures, prefix + "substitute_item_ids");
            }
        }
    }

    private static IEnumerable<Guid> Substitutes(BomComponentInput line) =>
        (line.SubstituteItemIds.Value ?? []).Select(id => Guid.TryParse(id, out var parsed) ? parsed : Guid.Empty).Where(id => id != Guid.Empty);
}
