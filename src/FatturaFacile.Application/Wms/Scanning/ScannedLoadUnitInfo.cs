// <copyright file="ScannedLoadUnitInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The load unit a scan points at.
/// </summary>
/// <param name="Id">The unit.</param>
/// <param name="Lpn">The plate number.</param>
/// <param name="Sscc">The SSCC.</param>
/// <param name="Status">The state.</param>
/// <param name="ContainerType">The container.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="BinId">The bin.</param>
public sealed record ScannedLoadUnitInfo(Guid Id, string Lpn, string? Sscc, string Status, string ContainerType, Guid WarehouseId, Guid? BinId);
