// <copyright file="LoadUnitRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The field rules of the load unit form, worded like the Laravel "LoadUnitRequest".
/// </summary>
public static class LoadUnitRules
{
    /// <summary>The heaviest weight (kg) a column can hold.</summary>
    public const decimal WeightLimit = 9_999_999m;

    /// <summary>The largest size (cm) a column can hold.</summary>
    public const decimal SizeLimit = 999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The form.</param>
    public static void Check(ICollection<ValidationFailure> failures, CreateLoadUnitCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
        ContractRules.OneOf(failures, "container_type", command.ContainerType, Presence.Required, WmsContainerTypes.All);
        ContractRules.Text(failures, "lpn", command.Lpn, Presence.Optional, LoadUnit.LpnMaxLength);
        WmsRules.CodeFormat(failures, "lpn", command.Lpn);
        ContractRules.Amount(failures, "tare_weight_kg", command.TareWeightKg, Presence.Optional, min: 0m, max: WeightLimit);
        ContractRules.Amount(failures, "max_weight_kg", command.MaxWeightKg, Presence.Optional, min: 0m, max: WeightLimit, minExclusive: true);
        ContractRules.Amount(failures, "length_cm", command.LengthCm, Presence.Optional, min: 0m, max: SizeLimit, minExclusive: true);
        ContractRules.Amount(failures, "width_cm", command.WidthCm, Presence.Optional, min: 0m, max: SizeLimit, minExclusive: true);
        ContractRules.Amount(failures, "height_cm", command.HeightCm, Presence.Optional, min: 0m, max: SizeLimit, minExclusive: true);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, LoadUnit.NotesMaxLength);
    }
}
