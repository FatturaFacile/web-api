// <copyright file="RotateVlmDeviceSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Issues a new callback secret for a lift ("POST /api/v1/wms/vlm/devices/{id}/rotate-secret"); the previous one stops working.
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record RotateVlmDeviceSecretCommand(Guid DeviceId) : ICommand<VlmDeviceSecretDto>;
