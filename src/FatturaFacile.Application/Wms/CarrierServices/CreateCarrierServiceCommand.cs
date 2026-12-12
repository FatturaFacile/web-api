// <copyright file="CreateCarrierServiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Creates a carrier service ("POST /api/v1/wms/carrier-services").
/// </summary>
public sealed record CreateCarrierServiceCommand : ICommand<CarrierServiceDto>, ITransactionalRequest, ICarrierServiceBody
{
    /// <summary>Gets the shipping carrier.</summary>
    public Optional<Guid?> ShippingCarrierId { get; init; }

    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the cut-off time ("H:i").</summary>
    public Optional<string?> CutoffTime { get; init; }

    /// <summary>Gets the volumetric divisor.</summary>
    public Optional<int?> VolumetricDivisor { get; init; }

    /// <summary>Gets the heaviest parcel in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the days in transit.</summary>
    public Optional<int?> TransitDays { get; init; }

    /// <summary>Gets the tracking URL template.</summary>
    public Optional<string?> TrackingUrlTemplate { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the rate card.</summary>
    public Optional<IReadOnlyList<CarrierRateBandInput>?> RateCard { get; init; }

    /// <summary>Gets a value indicating whether the service is usable; true when not sent.</summary>
    public Optional<bool?> IsActive { get; init; }
}
