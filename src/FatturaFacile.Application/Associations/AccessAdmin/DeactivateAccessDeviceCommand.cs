// <copyright file="DeactivateAccessDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Disables a reader.</summary>
/// <param name="DeviceId">The device.</param>
public sealed record DeactivateAccessDeviceCommand(Guid DeviceId) : IRequest<AccessDeviceDto>;
