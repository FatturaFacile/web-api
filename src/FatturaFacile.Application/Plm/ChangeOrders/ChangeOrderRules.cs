// <copyright file="ChangeOrderRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The rules of the change order form.</summary>
public static class ChangeOrderRules
{
    private const int MaxApprovers = 10;

    private const int MaxLines = 100;

    /// <summary>Checks the shape of a form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="form">The form.</param>
    /// <param name="presence">How the mandatory fields are required.</param>
    public static void Check(ICollection<ValidationFailure> failures, ChangeOrderFields form, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(form);
        ContractRules.Text(failures, "code", form.Code, presence, 40);
        ContractRules.Text(failures, "title", form.Title, presence, 160);
        ContractRules.Text(failures, "reason", form.Reason, presence, 5000);
        Choice(failures, "change_type", form.ChangeType, ChangeOrderVocabulary.ChangeTypes);
        Choice(failures, "priority", form.Priority, ChangeOrderVocabulary.Priorities);
        Choice(failures, "change_reason", form.ChangeReason, PlmVocabulary.ChangeReasons);
        Choice(failures, "existing_stock_disposition_rule", form.ExistingStockDispositionRule, PlmVocabulary.StockDispositionRules);
        ContractRules.Text(failures, "effective_date_or_lot_cutover", form.EffectiveDateOrLotCutover, Presence.Optional, 120);
        ContractRules.Text(failures, "lot_serial_cutover_code", form.LotSerialCutoverCode, Presence.Optional, 80);
        ContractRules.Text(failures, "notes", form.Notes, Presence.Optional, 2000);
        CheckApprovers(failures, form.Approvers.Value);
        CheckItems(failures, form.AffectedItems.Value);
        CheckBoms(failures, form.AffectedBoms.Value);
    }

    private static void Choice(ICollection<ValidationFailure> failures, string field, Optional<string?> value, IReadOnlyList<string> allowed)
    {
        if (value.HasValue)
        {
            ContractRules.OneOf(failures, field, value, Presence.RequiredWhenSent, allowed);
        }
    }

    private static void CheckApprovers(ICollection<ValidationFailure> failures, IReadOnlyList<string>? approvers)
    {
        if (approvers is null)
        {
            return;
        }

        if (approvers.Count > MaxApprovers)
        {
            ContractRules.Add(failures, "approvers", "The approvers field must not have more than 10 items.");
        }

        ClmValidation.Uuids(failures, "approvers", new Optional<IReadOnlyList<string>?>(approvers));
        if (new HashSet<string>(approvers, StringComparer.OrdinalIgnoreCase).Count != approvers.Count)
        {
            ContractRules.Add(failures, "approvers", "The approvers field has a duplicate value.");
        }
    }

    private static void CheckItems(ICollection<ValidationFailure> failures, IReadOnlyList<AffectedItemInput>? items)
    {
        if (items is null)
        {
            return;
        }

        if (items.Count > MaxLines)
        {
            ContractRules.Add(failures, "affected_items", "The affected items field must not have more than 100 items.");
        }

        for (var index = 0; index < items.Count; index++)
        {
            var line = items[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"affected_items.{index}.");
            _ = ContractRules.Filled(failures, prefix + "mfg_item_id", line.MfgItemId, Presence.Required);
            ContractRules.Text(failures, prefix + "to_revision", line.ToRevision, Presence.Required, 20);
            ContractRules.Text(failures, prefix + "change_summary", line.ChangeSummary, Presence.Optional, 2000);
            ContractRules.Text(failures, prefix + "cutover_mode", line.CutoverMode, Presence.Optional, 40);
            ContractRules.Text(failures, prefix + "lot_serial_cutover", line.LotSerialCutover, Presence.Optional, 80);
            if (line.DispositionRule.Value is not null)
            {
                ContractRules.OneOf(failures, prefix + "disposition_rule", line.DispositionRule, Presence.Optional, PlmVocabulary.StockDispositionRules);
            }
        }

        if (items.Where(i => i.MfgItemId.Value is not null).GroupBy(i => i.MfgItemId.Value).Any(g => g.Skip(1).Any()))
        {
            ContractRules.Add(failures, "affected_items", "Each item can be listed only once.");
        }
    }

    private static void CheckBoms(ICollection<ValidationFailure> failures, IReadOnlyList<AffectedBomInput>? boms)
    {
        if (boms is null)
        {
            return;
        }

        if (boms.Count > MaxLines)
        {
            ContractRules.Add(failures, "affected_boms", "The affected boms field must not have more than 100 items.");
        }

        for (var index = 0; index < boms.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"affected_boms.{index}.");
            _ = ContractRules.Filled(failures, prefix + "bom_id", boms[index].BomId, Presence.Required);
            ContractRules.Text(failures, prefix + "note", boms[index].Note, Presence.Optional, 2000);
        }
    }
}
