// <copyright file="GetScannerDeviceProvisioningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Builds the configuration payload that sets a terminal up ("GET /api/v1/wms/devices/{id}/provisioning").
/// </summary>
/// <param name="ScannerDeviceId">The device.</param>
public sealed record GetScannerDeviceProvisioningQuery(Guid ScannerDeviceId) : IQuery<ScannerProvisioningDto>;
