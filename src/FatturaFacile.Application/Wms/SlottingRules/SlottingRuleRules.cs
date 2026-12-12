// <copyright file="SlottingRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// The field rules of the slotting rule form, worded like the Laravel "SlottingRuleRequest". A creation requires the warehouse, the name
/// and the target bin type, a change only validates the fields it sends.
/// </summary>
public static class SlottingRuleRules
{
    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="warehouseId">The warehouse (creation only).</param>
    /// <param name="creating">Whether the rule is created (the required fields must be sent) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, ISlottingRuleBody body, Optional<Guid?> warehouseId, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        if (creating)
        {
            _ = ContractRules.Filled(failures, "warehouse_id", warehouseId, Presence.Required);
        }

        ContractRules.Text(failures, "name", body.Name, presence, SlottingRule.NameMaxLength);
        ContractRules.OneOf(failures, "abc_class", body.AbcClass, Presence.Optional, WmsAbcClasses.All);
        ContractRules.Amount(failures, "min_velocity", body.MinVelocity, Presence.Optional, 0m, SlottingRule.VelocityLimit);
        ContractRules.Amount(failures, "max_velocity", body.MaxVelocity, Presence.Optional, 0m, SlottingRule.VelocityLimit);
        ContractRules.OneOf(failures, "target_bin_type", body.TargetBinType, presence, WmsSlottingBinTypes.All);
        WmsRules.WholeNumberRange(failures, "priority", body.Priority, Presence.RequiredWhenSent, (0, SlottingRule.MaxPriority));
        _ = ContractRules.Filled(failures, "is_active", body.IsActive, Presence.RequiredWhenSent);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, SlottingRule.NotesMaxLength);
    }
}
