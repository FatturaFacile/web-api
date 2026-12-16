// <copyright file="GetWorkOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Reads a work order with its spare parts.</summary>
/// <param name="Id">The work order.</param>
public sealed record GetWorkOrderQuery(Guid Id) : IQuery<MaintenanceWorkOrderDetailDto>;
