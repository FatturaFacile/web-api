// <copyright file="CarrierServiceTermsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Builds the terms of a carrier service from a validated form.
/// </summary>
public static class CarrierServiceTermsReader
{
    /// <summary>Reads the terms of a new service, filling what the form leaves out with the defaults.</summary>
    /// <param name="body">The validated form.</param>
    /// <returns>The terms.</returns>
    public static CarrierServiceTerms ForCreate(ICarrierServiceBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return new CarrierServiceTerms
        {
            Code = body.Code.Value!,
            Name = body.Name.Value!,
            CutoffTime = WmsRules.ParseTime(body.CutoffTime.Value),
            VolumetricDivisor = body.VolumetricDivisor.Value!.Value,
            MaxWeightKg = body.MaxWeightKg.Value,
            TransitDays = body.TransitDays.Value,
            TrackingUrlTemplate = body.TrackingUrlTemplate.Value,
            Currency = body.Currency.Value!,
            RateCard = Bands(body.RateCard.Value),
            IsActive = body.IsActive.Value ?? true,
        };
    }

    /// <summary>Reads the terms of a changed service: a field that was not sent keeps its value.</summary>
    /// <param name="service">The service.</param>
    /// <param name="body">The validated form.</param>
    /// <returns>The terms.</returns>
    public static CarrierServiceTerms ForUpdate(CarrierService service, ICarrierServiceBody body)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(body);
        return new CarrierServiceTerms
        {
            Code = body.Code.Value ?? service.Code,
            Name = body.Name.Value ?? service.Name,
            CutoffTime = body.CutoffTime.HasValue ? WmsRules.ParseTime(body.CutoffTime.Value) : service.CutoffTime,
            VolumetricDivisor = body.VolumetricDivisor.Value ?? service.VolumetricDivisor,
            MaxWeightKg = body.MaxWeightKg.HasValue ? body.MaxWeightKg.Value : service.MaxWeightKg,
            TransitDays = body.TransitDays.HasValue ? body.TransitDays.Value : service.TransitDays,
            TrackingUrlTemplate = body.TrackingUrlTemplate.HasValue ? body.TrackingUrlTemplate.Value : service.TrackingUrlTemplate,
            Currency = body.Currency.Value ?? service.Currency,
            RateCard = body.RateCard.HasValue ? Bands(body.RateCard.Value) : service.RateCard,
            IsActive = body.IsActive.Value ?? service.IsActive,
        };
    }

    private static List<CarrierRateBand> Bands(IReadOnlyList<CarrierRateBandInput>? input) =>
        [.. (input ?? []).Select(b => new CarrierRateBand(b.Zone.Value!, b.MaxWeightKg.Value!.Value, b.Price.Value!.Value))];
}
