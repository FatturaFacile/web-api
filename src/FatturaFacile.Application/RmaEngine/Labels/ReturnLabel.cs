// <copyright file="ReturnLabel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// A prepaid return waybill a carrier booked.
/// </summary>
/// <param name="CarrierCode">The carrier code.</param>
/// <param name="CarrierName">The display name of the carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="Barcode">The scannable barcode of the return (its number).</param>
/// <param name="TrackingUrl">The public tracking page.</param>
public sealed record ReturnLabel(string CarrierCode, string CarrierName, string TrackingNumber, string Barcode, string TrackingUrl);
