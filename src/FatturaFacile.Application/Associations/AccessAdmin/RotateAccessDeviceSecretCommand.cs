// <copyright file="RotateAccessDeviceSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Replaces the secret of a reader.</summary>
/// <param name="DeviceId">The reader.</param>
public sealed record RotateAccessDeviceSecretCommand(Guid DeviceId) : IRequest<RotatedDeviceSecretDto>;
