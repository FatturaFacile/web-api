// <copyright file="ScannedExpiryInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The expiry of what was scanned.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Status">none, valid, near_expiry or expired.</param>
/// <param name="DaysLeft">The days left.</param>
public sealed record ScannedExpiryInfo(DateOnly? Date, string Status, int? DaysLeft);
