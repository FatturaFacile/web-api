// <copyright file="ScannedLotInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The lot a scan points at.
/// </summary>
/// <param name="Id">The lot, when it exists.</param>
/// <param name="LotNumber">The number.</param>
/// <param name="Exists">Whether the lot exists.</param>
/// <param name="ExpirationDate">The expiry day.</param>
/// <param name="IsQuarantined">Whether the lot is quarantined.</param>
/// <param name="AutoCreateEligible">Whether receiving may create it.</param>
public sealed record ScannedLotInfo(Guid? Id, string LotNumber, bool Exists, DateOnly? ExpirationDate, bool IsQuarantined, bool AutoCreateEligible);
