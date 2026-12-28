// <copyright file="RegisterAccessDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Registers a reader.</summary>
/// <param name="AreaId">The area.</param>
/// <param name="Name">The name.</param>
/// <param name="Direction">"in" (default), "out" or "both".</param>
public sealed record RegisterAccessDeviceCommand(Guid AreaId, string Name, string? Direction) : IRequest<RegisteredAccessDeviceDto>;
