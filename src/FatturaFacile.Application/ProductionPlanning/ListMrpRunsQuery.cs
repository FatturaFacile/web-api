// <copyright file="ListMrpRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Lists the runs, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListMrpRunsQuery(GridRequest Grid) : IQuery<GridResult<MrpRunDto>>;
