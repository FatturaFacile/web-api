// <copyright file="CarrierServiceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// The field rules of the carrier service form, worded like the Laravel "CarrierServiceRequest". A creation requires the core
/// fields, a change only validates the fields it sends.
/// </summary>
public static class CarrierServiceRules
{
    /// <summary>The most lines of a rate card.</summary>
    public const int MaxRateBands = 500;

    private const int ZoneMaxLength = 40;
    private const int MinDivisor = 1000;
    private const int MaxDivisor = 20000;
    private const int MaxTransitDays = 60;
    private const decimal MaxPrice = 9_999_999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the service is created (the core fields are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, ICarrierServiceBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, CarrierService.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        ContractRules.Text(failures, "name", body.Name, presence, CarrierService.NameMaxLength);
        WmsRules.TimeOfDay(failures, "cutoff_time", body.CutoffTime);
        ClmValidation.Whole(failures, "volumetric_divisor", body.VolumetricDivisor, presence, MinDivisor, MaxDivisor);
        ContractRules.Amount(failures, "max_weight_kg", body.MaxWeightKg, Presence.Optional, 0m, MaxPrice, minExclusive: true);
        ClmValidation.Whole(failures, "transit_days", body.TransitDays, Presence.Optional, 0, MaxTransitDays);
        ContractRules.Text(failures, "tracking_url_template", body.TrackingUrlTemplate, Presence.Optional, CarrierService.TrackingUrlMaxLength);
        ClmValidation.ExactLength(failures, "currency", body.Currency, presence, CarrierService.CurrencyLength);
        CheckRateCard(failures, body.RateCard);
    }

    private static void CheckRateCard(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<CarrierRateBandInput>?> rateCard)
    {
        if (rateCard.Value is not { } bands)
        {
            return;
        }

        if (bands.Count > MaxRateBands)
        {
            ContractRules.Add(failures, "rate_card", $"The rate card field must not have more than {MaxRateBands.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < bands.Count; index++)
        {
            var path = $"rate_card.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Text(failures, path + "zone", bands[index].Zone, Presence.Required, ZoneMaxLength);
            ContractRules.Amount(failures, path + "max_weight_kg", bands[index].MaxWeightKg, Presence.Required, 0m, MaxPrice, minExclusive: true);
            ContractRules.Amount(failures, path + "price", bands[index].Price, Presence.Required, 0m, MaxPrice);
        }
    }
}
