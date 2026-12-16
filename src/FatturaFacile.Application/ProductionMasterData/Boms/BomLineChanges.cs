// <copyright file="BomLineChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Applies the changes of a revision to the lines of its source.</summary>
public static class BomLineChanges
{
    /// <summary>Applies the changes.</summary>
    /// <param name="source">The lines of the source revision.</param>
    /// <param name="changes">The changes.</param>
    /// <returns>The lines of the new revision.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A change does not fit the lines.</exception>
    public static IReadOnlyList<BomComponentInput> Apply(IReadOnlyList<BillOfMaterialsComponent> source, IReadOnlyList<BomComponentInput> changes)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(changes);
        var lines = source.Select(Copy).ToList();
        foreach (var change in changes)
        {
            var action = change.Action.Value!;
            var index = lines.FindIndex(l => l.ComponentItemId.Value == change.ComponentItemId.Value);
            var adding = string.Equals(action, "add", StringComparison.Ordinal);
            if (adding == (index >= 0))
            {
                throw MasterDataErrors.BomComponentChange(action);
            }

            if (adding)
            {
                lines.Add(change);
            }
            else if (string.Equals(action, "remove", StringComparison.Ordinal))
            {
                lines.RemoveAt(index);
            }
            else
            {
                lines[index] = Merge(lines[index], change);
            }
        }

        return lines.Count > 0 ? lines : throw MasterDataErrors.BomWithoutComponents();
    }

    private static BomComponentInput Copy(BillOfMaterialsComponent line) => new()
    {
        ComponentItemId = new(line.ComponentItemId),
        QuantityPer = new(line.QuantityPer),
        Sequence = new(line.Sequence),
        ScrapPercentage = new(line.ScrapPercentage),
        YieldPercentage = new(line.YieldPercentage),
        IsPhantom = new(line.IsPhantom),
        IssueMethod = new(line.IssueMethod),
        OperationSequence = new(line.OperationSequence),
        FixedScrapQuantity = new(line.FixedScrapQuantity),
        SubstituteItemIds = new Optional<IReadOnlyList<string>?>([.. line.SubstituteItemIds.Select(id => id.ToString())]),
        Notes = new(line.Notes),
    };

    private static BomComponentInput Merge(BomComponentInput line, BomComponentInput change) => line with
    {
        QuantityPer = change.QuantityPer.Value is null ? line.QuantityPer : change.QuantityPer,
        Sequence = change.Sequence.HasValue ? change.Sequence : line.Sequence,
        ScrapPercentage = change.ScrapPercentage.HasValue ? change.ScrapPercentage : line.ScrapPercentage,
        YieldPercentage = change.YieldPercentage.HasValue ? change.YieldPercentage : line.YieldPercentage,
        IsPhantom = change.IsPhantom.HasValue ? change.IsPhantom : line.IsPhantom,
        IssueMethod = change.IssueMethod.HasValue ? change.IssueMethod : line.IssueMethod,
        OperationSequence = change.OperationSequence.HasValue ? change.OperationSequence : line.OperationSequence,
        FixedScrapQuantity = change.FixedScrapQuantity.HasValue ? change.FixedScrapQuantity : line.FixedScrapQuantity,
        SubstituteItemIds = change.SubstituteItemIds.HasValue ? change.SubstituteItemIds : line.SubstituteItemIds,
        Notes = change.Notes.HasValue ? change.Notes : line.Notes,
    };
}
