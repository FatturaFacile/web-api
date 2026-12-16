// <copyright file="ListBomsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Lists the revisions.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MfgItemId">The produced item.</param>
/// <param name="Status">The status.</param>
/// <param name="Search">A part of the number, name, item code or item name.</param>
public sealed record ListBomsQuery(GridRequest Grid, string? MfgItemId, string? Status, string? Search) : IQuery<GridResult<BomDto>>;
