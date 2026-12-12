// <copyright file="ShipmentDestination.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// Where a shipment goes.
/// </summary>
/// <param name="Name">The recipient name.</param>
/// <param name="Address">The street address.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="Country">The two letter country code.</param>
/// <param name="RateZone">The zone of the rate card.</param>
public sealed record ShipmentDestination(string Name, string Address, string PostalCode, string City, string? Phone, string Country, string? RateZone);
