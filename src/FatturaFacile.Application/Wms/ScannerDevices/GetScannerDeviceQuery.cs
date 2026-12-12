// <copyright file="GetScannerDeviceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Reads a scanning device ("GET /api/v1/wms/devices/{id}").
/// </summary>
/// <param name="ScannerDeviceId">The device.</param>
public sealed record GetScannerDeviceQuery(Guid ScannerDeviceId) : IQuery<ScannerDeviceDto>;
