// <copyright file="ShipmentWaybillSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The sending warehouse of a waybill.
/// </summary>
/// <param name="Name">The warehouse name.</param>
/// <param name="City">The city.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Country">The country code.</param>
public sealed record ShipmentWaybillSender(string Name, string? City, string? PostalCode, string? Country);
