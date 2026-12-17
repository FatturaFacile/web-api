// <copyright file="ListEngineeringChangesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Lists the engineering changes.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
public sealed record ListEngineeringChangesQuery(GridRequest Grid, string? Status) : IQuery<GridResult<EngineeringChangeDto>>;
