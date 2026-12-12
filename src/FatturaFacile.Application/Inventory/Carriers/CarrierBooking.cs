// <copyright file="CarrierBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// What a carrier answers to the booking of a parcel.
/// </summary>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="LabelFormat">The format of the label ("html", "pdf", "png" or "zpl").</param>
/// <param name="LabelContent">The label: text, or base64 for a binary format.</param>
/// <param name="CarrierReference">The reference of the carrier, if any.</param>
public sealed record CarrierBooking(string TrackingNumber, string LabelFormat, string LabelContent, string? CarrierReference = null);
