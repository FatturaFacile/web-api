// <copyright file="CarrierRateRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The parcel a carrier is asked to price.
/// </summary>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms, if known.</param>
/// <param name="Recipient">The address of the recipient.</param>
public sealed record CarrierRateRequest(int PackagesCount, decimal? GrossWeightKg, CarrierRecipient Recipient);
