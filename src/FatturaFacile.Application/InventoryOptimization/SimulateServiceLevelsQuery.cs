// <copyright file="SimulateServiceLevelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The simulate service levels query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="ServiceLevels">The service levels.</param>
public sealed record SimulateServiceLevelsQuery(Guid? WarehouseId, IReadOnlyDictionary<string, double>? ServiceLevels) : IRequest<SimulationDto>;
