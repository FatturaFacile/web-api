// <copyright file="CarrierRateBand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A line of the rate card of a carrier service: the price up to a weight in a zone.
/// </summary>
/// <param name="Zone">The destination zone.</param>
/// <param name="MaxWeightKg">The heaviest parcel the price covers, in kilograms.</param>
/// <param name="Price">The price.</param>
public sealed record CarrierRateBand(string Zone, decimal MaxWeightKg, decimal Price);
