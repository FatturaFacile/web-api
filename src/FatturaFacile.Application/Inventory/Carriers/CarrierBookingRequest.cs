// <copyright file="CarrierBookingRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The parcel to book with a carrier.
/// </summary>
/// <param name="ShipmentNumber">The number of the shipment.</param>
/// <param name="PackagesCount">The number of packages.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms, if known.</param>
/// <param name="Recipient">The recipient.</param>
/// <param name="LabelFormat">The label format asked for, if any.</param>
/// <param name="ServiceCode">The service asked for, if any.</param>
public sealed record CarrierBookingRequest(string ShipmentNumber, int PackagesCount, decimal? GrossWeightKg, CarrierRecipient Recipient, string? LabelFormat, string? ServiceCode);
