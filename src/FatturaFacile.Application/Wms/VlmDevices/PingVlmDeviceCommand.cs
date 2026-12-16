// <copyright file="PingVlmDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Asks the gateway of a lift whether it answers and records the result on the lift
/// ("POST /api/v1/wms/vlm/devices/{id}/ping").
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record PingVlmDeviceCommand(Guid DeviceId) : ICommand<VlmDeviceDto>;
