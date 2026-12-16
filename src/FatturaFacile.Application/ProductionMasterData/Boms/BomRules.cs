// <copyright file="BomRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>The rules of the bill of materials forms.</summary>
public static class BomRules
{
    private const int MaxLines = 500;

    private const int MaxSubstitutes = 10;

    private static readonly string[] Actions = ["add", "update", "remove"];

    /// <summary>Checks the header fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void CheckHeader(ICollection<ValidationFailure> failures, BomFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "bom_number", body.BomNumber, Presence.Optional, 50);
        ContractRules.Text(failures, "revision", body.Revision, Presence.Optional, 20);
        ContractRules.OneOf(failures, "bom_type", body.BomType, Presence.Optional, ManufacturingVocabulary.BomTypes);
        ContractRules.Amount(failures, "base_quantity", body.BaseQuantity, Presence.Optional, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        ContractRules.Text(failures, "uom", body.Uom, Presence.Optional, 20);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 5000);
        if (body.EffectiveTo.Value < body.EffectiveFrom.Value)
        {
            ContractRules.Add(failures, "effective_to", "The effective to field must be a date after or equal to effective from.");
        }
    }

    /// <summary>Checks the lines.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="changes">Whether the lines are the changes of a revision.</param>
    public static void CheckLines(ICollection<ValidationFailure> failures, IReadOnlyList<BomComponentInput> lines, bool changes)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (lines.Count > MaxLines || (!changes && lines.Count == 0))
        {
            MasterDataRules.Invalid(failures, "components");
            return;
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var prefix = $"components.{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}.";
            if (changes)
            {
                ContractRules.OneOf(failures, prefix + "action", line.Action, Presence.Required, Actions);
            }

            if (ContractRules.Filled(failures, prefix + "component_item_id", line.ComponentItemId, Presence.Required) && !seen.Add(line.ComponentItemId.Value!.Value))
            {
                ContractRules.Add(failures, prefix + "component_item_id", "The component item id field has a duplicate value.");
            }

            var quantity = !changes || string.Equals(line.Action.Value, "add", StringComparison.Ordinal) ? Presence.Required : Presence.Optional;
            CheckLine(failures, prefix, line, quantity);
        }
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string prefix, BomComponentInput line, Presence quantity)
    {
        ContractRules.Amount(failures, prefix + "quantity_per", line.QuantityPer, quantity, 0m, MasterDataRules.MaxAmount, minExclusive: true);
        MasterDataRules.Range(failures, prefix + "sequence", line.Sequence, Presence.Optional, 1, 99999);
        ContractRules.Amount(failures, prefix + "scrap_percentage", line.ScrapPercentage, Presence.Optional, 0m, 999m);
        ContractRules.Amount(failures, prefix + "yield_percentage", line.YieldPercentage, Presence.Optional, 0m, 100m, minExclusive: true);
        ContractRules.OneOf(failures, prefix + "issue_method", line.IssueMethod, Presence.Optional, ManufacturingVocabulary.IssueMethods);
        MasterDataRules.Range(failures, prefix + "operation_sequence", line.OperationSequence, Presence.Optional, 1, 99999);
        ContractRules.Amount(failures, prefix + "fixed_scrap_quantity", line.FixedScrapQuantity, Presence.Optional, 0m, MasterDataRules.MaxAmount);
        ContractRules.Text(failures, prefix + "notes", line.Notes, Presence.Optional, 1000);
        if (line.SubstituteItemIds.Value is { } ids && (ids.Count > MaxSubstitutes || ids.Any(id => !Guid.TryParse(id, out _))))
        {
            MasterDataRules.Invalid(failures, prefix + "substitute_item_ids");
        }
    }
}
