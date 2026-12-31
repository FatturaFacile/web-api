// <copyright file="DeleteMaintenanceWindowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Cancels a maintenance window.</summary>
/// <param name="Id">The window.</param>
public sealed record DeleteMaintenanceWindowCommand(Guid Id) : IRequest;
