// <copyright file="DecodedEpc.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Decoding;

/// <summary>
/// The content of an RFID tag.
/// </summary>
/// <param name="Scheme">The encoding scheme.</param>
/// <param name="Gtin">The GTIN of an item tag.</param>
/// <param name="Serial">The serial number of an item tag.</param>
/// <param name="Sscc">The SSCC of a logistic unit tag.</param>
/// <param name="Filter">The filter value.</param>
/// <param name="Uri">The tag identity.</param>
public sealed record DecodedEpc(string Scheme, string? Gtin, string? Serial, string? Sscc, int? Filter, string Uri);
