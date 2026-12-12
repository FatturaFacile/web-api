// <copyright file="UpdateCarrierServiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Changes a carrier service ("PUT /api/v1/wms/carrier-services/{id}"); a field that is not sent stays as it is. The carrier never
/// changes.
/// </summary>
/// <param name="CarrierServiceId">The service.</param>
public sealed record UpdateCarrierServiceCommand(Guid CarrierServiceId) : ICommand<CarrierServiceDto>, ITransactionalRequest, ICarrierServiceBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the cut-off time ("H:i"); null clears it.</summary>
    public Optional<string?> CutoffTime { get; init; }

    /// <summary>Gets the volumetric divisor.</summary>
    public Optional<int?> VolumetricDivisor { get; init; }

    /// <summary>Gets the heaviest parcel in kilograms; null clears it.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the days in transit; null clears it.</summary>
    public Optional<int?> TransitDays { get; init; }

    /// <summary>Gets the tracking URL template; null clears it.</summary>
    public Optional<string?> TrackingUrlTemplate { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the rate card; null empties it.</summary>
    public Optional<IReadOnlyList<CarrierRateBandInput>?> RateCard { get; init; }

    /// <summary>Gets a value indicating whether the service is usable.</summary>
    public Optional<bool?> IsActive { get; init; }
}
