// <copyright file="ListShortagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Lists shortages by required date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MrpRunId">The run filter.</param>
public sealed record ListShortagesQuery(GridRequest Grid, string? MrpRunId) : IQuery<GridResult<MrpShortageDto>>;
