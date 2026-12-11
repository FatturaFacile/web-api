// <copyright file="ReturnLabelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// The barcode and the shipping label payload of a return.
/// </summary>
/// <param name="RmaNumber">The return number.</param>
/// <param name="RmaBarcode">The barcode.</param>
/// <param name="BarcodeFormat">The symbology of the barcode.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="GeneratedAt">When the label was built.</param>
public sealed record ReturnLabelDto(string RmaNumber, string RmaBarcode, string BarcodeFormat, string Carrier, string TrackingNumber, DateTime GeneratedAt);
