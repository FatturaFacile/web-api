// <copyright file="CarrierRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// A service a carrier offers for a parcel, with its price.
/// </summary>
/// <param name="ServiceCode">The code of the service.</param>
/// <param name="ServiceName">The name of the service.</param>
/// <param name="Amount">The price.</param>
/// <param name="Currency">The currency of the price.</param>
/// <param name="TransitDays">The days in transit, if known.</param>
/// <param name="EstimatedDelivery">The estimated delivery, if known.</param>
public sealed record CarrierRateDto(string ServiceCode, string ServiceName, string Amount, string Currency, int? TransitDays, string? EstimatedDelivery);
