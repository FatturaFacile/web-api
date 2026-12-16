// <copyright file="GetMaintenancePlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Reads a maintenance plan.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetMaintenancePlanQuery(Guid Id) : IQuery<MaintenancePlanDto>;
