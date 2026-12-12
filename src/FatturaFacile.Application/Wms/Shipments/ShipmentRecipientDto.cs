// <copyright file="ShipmentRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The recipient of a shipment.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Address">The street address.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Phone">The phone.</param>
public sealed record ShipmentRecipientDto(string Name, string Address, string PostalCode, string City, string? Phone);
