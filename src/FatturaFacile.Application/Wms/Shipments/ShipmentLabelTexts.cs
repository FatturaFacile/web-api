// <copyright file="ShipmentLabelTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// The captions of the PDF shipping label.
/// </summary>
/// <param name="Parcels">Parcels caption.</param>
/// <param name="Pallets">Pallets caption.</param>
/// <param name="ChargeableWeight">Chargeable weight caption.</param>
public sealed record ShipmentLabelTexts(string Parcels, string Pallets, string ChargeableWeight);
