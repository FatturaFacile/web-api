// <copyright file="ListRtiCyclesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the sanitation cycles.</summary>
/// <param name="Status">The status.</param>
/// <param name="UnitId">The unit identifier.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiCyclesQuery(string? Status, Guid? UnitId, int Page, int PerPage) : IQuery<GridPagedResult<RtiCycleDto>>;
