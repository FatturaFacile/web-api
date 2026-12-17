// <copyright file="ListRoutingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Lists the routings.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MfgItemId">The produced item.</param>
public sealed record ListRoutingsQuery(GridRequest Grid, string? MfgItemId) : IQuery<GridResult<RoutingDto>>;
