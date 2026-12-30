// <copyright file="ListCalculatedMeasuresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the calculated measures.</summary>
/// <param name="Grid">Paging, sorting and filtering.</param>
/// <param name="Dataset">An optional dataset.</param>
public sealed record ListCalculatedMeasuresQuery(GridRequest Grid, string? Dataset) : IQuery<GridResult<CalculatedMeasureDto>>;
