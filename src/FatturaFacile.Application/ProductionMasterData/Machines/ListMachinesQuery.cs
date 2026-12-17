// <copyright file="ListMachinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Lists the machines.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WorkCenterId">The work center filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListMachinesQuery(GridRequest Grid, string? WorkCenterId, string? Status) : IQuery<GridResult<MachineDto>>;
