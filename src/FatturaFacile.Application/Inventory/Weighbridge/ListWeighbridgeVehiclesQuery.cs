// <copyright file="ListWeighbridgeVehiclesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Lists the vehicle cards by plate.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWeighbridgeVehiclesQuery(GridRequest Grid) : IQuery<GridResult<WeighbridgeVehicleDto>>;
