// <copyright file="ListMrpRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Lists the runs.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
public sealed record ListMrpRunsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<MrpRunDto>>;
