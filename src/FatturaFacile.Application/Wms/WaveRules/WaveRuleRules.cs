// <copyright file="WaveRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// The field rules of the wave rule form, worded like the Laravel "WaveRuleRequest". A creation requires the warehouse and the name, a
/// change only validates the fields it sends.
/// </summary>
public static class WaveRuleRules
{
    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="warehouseId">The warehouse (creation only).</param>
    /// <param name="creating">Whether the rule is created (the warehouse and the name are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IWaveRuleBody body, Optional<Guid?> warehouseId, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (creating)
        {
            _ = ContractRules.Filled(failures, "warehouse_id", warehouseId, Presence.Required);
        }

        ContractRules.Text(failures, "name", body.Name, creating ? Presence.Required : Presence.RequiredWhenSent, WaveRule.NameMaxLength);
        WmsRules.WholeNumberRange(failures, "min_priority", body.MinPriority, Presence.Optional, (0, WaveRule.MaxMinPriority));
        WmsRules.WholeNumberRange(failures, "due_within_hours", body.DueWithinHours, Presence.Optional, (0, WaveRule.MaxDueWithinHours));
        ContractRules.Text(failures, "reference_prefix", body.ReferencePrefix, Presence.Optional, WaveRule.ReferencePrefixMaxLength);
        WmsRules.WholeNumberRange(failures, "min_tasks", body.MinTasks, Presence.RequiredWhenSent, (1, WaveRule.TaskLimit));
        WmsRules.WholeNumberRange(failures, "max_tasks", body.MaxTasks, Presence.RequiredWhenSent, (1, WaveRule.TaskLimit));
        WmsRules.WholeNumberRange(failures, "priority", body.Priority, Presence.RequiredWhenSent, (0, WaveRule.MaxPriority));
        _ = ContractRules.Filled(failures, "is_active", body.IsActive, Presence.RequiredWhenSent);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, WaveRule.NotesMaxLength);
    }
}
