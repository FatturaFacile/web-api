// <copyright file="GetVlmDeviceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Reads a vertical lift module ("GET /api/v1/wms/vlm/devices/{id}").
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record GetVlmDeviceQuery(Guid DeviceId) : IQuery<VlmDeviceDto>;
