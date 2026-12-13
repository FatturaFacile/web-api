// <copyright file="GetScanOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Reads the scanning overview.
/// </summary>
/// <param name="WarehouseId">The warehouse filter.</param>
public sealed record GetScanOverviewQuery(string? WarehouseId) : IQuery<ScanOverviewDto>;
