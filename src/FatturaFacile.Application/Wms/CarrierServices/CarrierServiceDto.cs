// <copyright file="CarrierServiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// A carrier service (Laravel "CarrierServiceResource").
/// </summary>
/// <param name="Id">The service.</param>
/// <param name="ShippingCarrierId">The carrier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="CutoffTime">The cut-off time ("HH:mm").</param>
/// <param name="VolumetricDivisor">The volumetric divisor.</param>
/// <param name="MaxWeightKg">The heaviest parcel in kilograms.</param>
/// <param name="TransitDays">The days in transit.</param>
/// <param name="TrackingUrlTemplate">The tracking URL template.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RateCard">The rate card.</param>
/// <param name="IsActive">Whether the service is usable.</param>
/// <param name="Carrier">The carrier summary.</param>
/// <param name="CreatedAt">When the service was created.</param>
public sealed record CarrierServiceDto(
    Guid Id,
    Guid ShippingCarrierId,
    string Code,
    string Name,
    string? CutoffTime,
    int VolumetricDivisor,
    decimal? MaxWeightKg,
    int? TransitDays,
    string? TrackingUrlTemplate,
    string Currency,
    IReadOnlyList<CarrierRateBand> RateCard,
    bool IsActive,
    WmsRefDto? Carrier,
    DateTime? CreatedAt);
