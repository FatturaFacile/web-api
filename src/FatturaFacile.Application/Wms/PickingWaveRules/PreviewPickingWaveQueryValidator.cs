// <copyright file="PreviewPickingWaveQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Validates <see cref="PreviewPickingWaveQuery"/>, worded like the Laravel "PickingWaveGenerateRequest".
/// </summary>
public sealed class PreviewPickingWaveQueryValidator : AbstractValidator<PreviewPickingWaveQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewPickingWaveQueryValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public PreviewPickingWaveQueryValidator(PickingWavePreviewLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((query, failures) => Check(failures, query));
        this.CheckLookups((query, failures, cancellationToken) => lookups.CheckAsync(failures, query, cancellationToken));
    }

    private static void Check(ICollection<ValidationFailure> failures, PreviewPickingWaveQuery query)
    {
        ContractRules.OneOf(failures, "strategy", query.Strategy, Presence.Optional, WmsPickingStrategies.Values);
        CheckIds(failures, "carrier_ids", query.CarrierIds, PickingWaveRule.MaxCarriers);
        if (query.DeliveryDateFrom.Value is { } from && query.DeliveryDateTo.Value is { } to && to < from)
        {
            ContractRules.Add(failures, "delivery_date_to", "The delivery date to field must be a date after or equal to delivery date from.");
        }

        WmsRules.TimeOfDay(failures, "cutoff_time", query.CutoffTime);
        ContractRules.Text(failures, "shipping_zone", query.ShippingZone, Presence.Optional, PickingWaveRule.ShippingZoneMaxLength);
        CheckCountries(failures, query.CountryCodes);
        CheckPrefixes(failures, query.PostalCodePrefixes);
        ContractRules.OneOf(failures, "delivery_priority", query.DeliveryPriority, Presence.Optional, WmsDeliveryPriorities.Values);
        WmsRules.WholeNumberRange(failures, "max_orders", query.MaxOrders, Presence.Optional, (1, PickingWaveRule.MaxOrdersLimit));
        WmsRules.WholeNumberRange(failures, "max_lines", query.MaxLines, Presence.Optional, (1, PickingWaveRule.MaxLinesLimit));
        ContractRules.Amount(failures, "max_weight_kg", query.MaxWeightKg, Presence.Optional, PickingWaveRule.MinWeightLimit, PickingWaveRule.MaxWeightLimit);
        CheckIds(failures, "sales_order_ids", query.SalesOrderIds, PickingWaveRule.MaxOrdersLimit);
    }

    private static void CheckIds(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> ids, int max)
    {
        if (ids.Value is not { } values)
        {
            return;
        }

        if (values.Count > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not have more than {max.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < values.Count; index++)
        {
            if (!Guid.TryParse(values[index], out _))
            {
                var path = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, path, $"The {ContractRules.Label(path)} field must be a valid UUID.");
            }
        }
    }

    private static void CheckCountries(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> countries)
    {
        if (countries.Value is not { } codes)
        {
            return;
        }

        if (codes.Count > PickingWaveRule.MaxCountryCodes)
        {
            ContractRules.Add(failures, "country_codes", "The country codes field must not have more than 60 items.");
        }

        for (var index = 0; index < codes.Count; index++)
        {
            var path = "country_codes." + index.ToString(CultureInfo.InvariantCulture);
            if (codes[index].Length != 2)
            {
                ContractRules.Add(failures, path, $"The {ContractRules.Label(path)} field must be 2 characters.");
            }

            if (!codes[index].All(char.IsAsciiLetter))
            {
                ContractRules.Add(failures, path, $"The {ContractRules.Label(path)} field must only contain letters.");
            }
        }
    }

    private static void CheckPrefixes(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> prefixes)
    {
        if (prefixes.Value is not { } values)
        {
            return;
        }

        if (values.Count > PickingWaveRule.MaxPostalPrefixes)
        {
            ContractRules.Add(failures, "postal_code_prefixes", "The postal code prefixes field must not have more than 100 items.");
        }

        for (var index = 0; index < values.Count; index++)
        {
            if (values[index].Length > PickingWaveRule.PostalPrefixMaxLength)
            {
                var path = "postal_code_prefixes." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, path, $"The {ContractRules.Label(path)} field must not be greater than 10 characters.");
            }
        }
    }
}
