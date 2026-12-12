// <copyright file="CarrierRateBandInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// A line of the rate card of a carrier service as sent by the client.
/// </summary>
/// <param name="Zone">The destination zone.</param>
/// <param name="MaxWeightKg">The heaviest parcel the price covers, in kilograms.</param>
/// <param name="Price">The price.</param>
public sealed record CarrierRateBandInput(Optional<string?> Zone, Optional<decimal?> MaxWeightKg, Optional<decimal?> Price);
