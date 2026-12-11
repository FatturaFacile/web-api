// <copyright file="TrackingEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The lot, serial number and expiry of a part of a received line, as the tracking validator reads it.
/// </summary>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record TrackingEntry(string? LotNumber, string? SerialNumber, DateOnly? ExpirationDate, decimal Quantity);
