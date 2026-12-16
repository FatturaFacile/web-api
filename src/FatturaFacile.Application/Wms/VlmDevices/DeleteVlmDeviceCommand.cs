// <copyright file="DeleteVlmDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// Deletes a vertical lift module ("DELETE /api/v1/wms/vlm/devices/{id}"): a soft delete, refused while the lift has open requests.
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record DeleteVlmDeviceCommand(Guid DeviceId) : ICommand<Unit>, ITransactionalRequest;
