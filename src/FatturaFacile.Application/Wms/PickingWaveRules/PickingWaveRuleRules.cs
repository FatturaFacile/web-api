// <copyright file="PickingWaveRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The field rules of the picking wave rule form, worded like the Laravel "PickingWaveRuleRequest". A creation requires the warehouse,
/// the name and the code, a change only validates the fields it sends.
/// </summary>
public static class PickingWaveRuleRules
{
    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="warehouseId">The warehouse (creation only).</param>
    /// <param name="creating">Whether the rule is created (the warehouse, the name and the code are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IPickingWaveRuleBody body, Optional<Guid?> warehouseId, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        if (creating)
        {
            _ = ContractRules.Filled(failures, "warehouse_id", warehouseId, Presence.Required);
        }

        ContractRules.Text(failures, "name", body.Name, presence, PickingWaveRule.NameMaxLength);
        ContractRules.Text(failures, "code", body.Code, presence, PickingWaveRule.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        _ = ContractRules.Filled(failures, "is_active", body.IsActive, Presence.RequiredWhenSent);
        WmsRules.WholeNumberRange(failures, "priority", body.Priority, Presence.RequiredWhenSent, (0, PickingWaveRule.MaxPriority));
        CheckCarriers(failures, body.CarrierIds);
        WmsRules.TimeOfDay(failures, "cutoff_time", body.CutoffTime);
        ContractRules.OneOf(failures, "delivery_priority", body.DeliveryPriority, Presence.RequiredWhenSent, WmsDeliveryPriorities.Values);
        ContractRules.Text(failures, "shipping_zone", body.ShippingZone, Presence.Optional, PickingWaveRule.ShippingZoneMaxLength);
        CheckCountries(failures, body.CountryCodes);
        CheckPostalPrefixes(failures, body.PostalCodePrefixes);
        _ = ContractRules.Filled(failures, "single_line_only", body.SingleLineOnly, Presence.RequiredWhenSent);
        WmsRules.WholeNumberRange(failures, "max_orders_per_wave", body.MaxOrdersPerWave, Presence.Optional, (1, PickingWaveRule.MaxOrdersLimit));
        WmsRules.WholeNumberRange(failures, "max_lines_per_wave", body.MaxLinesPerWave, Presence.Optional, (1, PickingWaveRule.MaxLinesLimit));
        ContractRules.Amount(failures, "max_total_weight_kg", body.MaxTotalWeightKg, Presence.Optional, PickingWaveRule.MinWeightLimit, PickingWaveRule.MaxWeightLimit);
        ContractRules.OneOf(failures, "default_picking_strategy", body.DefaultPickingStrategy, Presence.RequiredWhenSent, WmsPickingStrategies.Values);
        _ = ContractRules.Filled(failures, "auto_release", body.AutoRelease, Presence.RequiredWhenSent);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, PickingWaveRule.NotesMaxLength);
    }

    private static void CheckCarriers(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> carriers)
    {
        if (carriers.Value is not { } ids)
        {
            return;
        }

        CheckCount(failures, "carrier_ids", ids.Count, PickingWaveRule.MaxCarriers);
        for (var index = 0; index < ids.Count; index++)
        {
            if (!Guid.TryParse(ids[index], out _))
            {
                var field = Indexed("carrier_ids", index);
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
            }
        }
    }

    private static void CheckCountries(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> countries)
    {
        if (countries.Value is not { } codes)
        {
            return;
        }

        CheckCount(failures, "country_codes", codes.Count, PickingWaveRule.MaxCountryCodes);
        for (var index = 0; index < codes.Count; index++)
        {
            var field = Indexed("country_codes", index);
            if (codes[index].Length != 2)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 2 characters.");
            }

            if (!codes[index].All(char.IsAsciiLetter))
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must only contain letters.");
            }
        }
    }

    private static void CheckPostalPrefixes(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> prefixes)
    {
        if (prefixes.Value is not { } values)
        {
            return;
        }

        CheckCount(failures, "postal_code_prefixes", values.Count, PickingWaveRule.MaxPostalPrefixes);
        for (var index = 0; index < values.Count; index++)
        {
            if (values[index].Length > PickingWaveRule.PostalPrefixMaxLength)
            {
                var field = Indexed("postal_code_prefixes", index);
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {PickingWaveRule.PostalPrefixMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }

    private static void CheckCount(ICollection<ValidationFailure> failures, string field, int count, int max)
    {
        if (count > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not have more than {max.ToString(CultureInfo.InvariantCulture)} items.");
        }
    }

    private static string Indexed(string field, int index) => field + "." + index.ToString(CultureInfo.InvariantCulture);
}
