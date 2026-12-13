// <copyright file="ScannedSerialInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The serial number a scan points at.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="SerialNumber">The number.</param>
/// <param name="Status">The state.</param>
/// <param name="WarehouseBinId">Where it is.</param>
/// <param name="LotId">The lot.</param>
public sealed record ScannedSerialInfo(Guid Id, string SerialNumber, string Status, Guid? WarehouseBinId, Guid? LotId);
