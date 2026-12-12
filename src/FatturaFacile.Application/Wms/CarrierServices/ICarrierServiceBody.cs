// <copyright file="ICarrierServiceBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// The fields the creation and the change of a carrier service share.
/// </summary>
public interface ICarrierServiceBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the cut-off time ("H:i").</summary>
    public Optional<string?> CutoffTime { get; }

    /// <summary>Gets the volumetric divisor.</summary>
    public Optional<int?> VolumetricDivisor { get; }

    /// <summary>Gets the heaviest parcel in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; }

    /// <summary>Gets the days in transit.</summary>
    public Optional<int?> TransitDays { get; }

    /// <summary>Gets the tracking URL template.</summary>
    public Optional<string?> TrackingUrlTemplate { get; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the rate card.</summary>
    public Optional<IReadOnlyList<CarrierRateBandInput>?> RateCard { get; }

    /// <summary>Gets a value indicating whether the service is usable.</summary>
    public Optional<bool?> IsActive { get; }
}
