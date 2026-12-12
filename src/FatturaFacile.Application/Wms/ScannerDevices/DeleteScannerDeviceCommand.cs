// <copyright file="DeleteScannerDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Removes a device from the registry ("DELETE /api/v1/wms/devices/{id}"): a soft delete, its scan history stays.
/// </summary>
/// <param name="ScannerDeviceId">The device.</param>
public sealed record DeleteScannerDeviceCommand(Guid ScannerDeviceId) : ICommand<Unit>, ITransactionalRequest;
