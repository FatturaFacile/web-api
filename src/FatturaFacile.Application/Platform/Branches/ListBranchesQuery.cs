// <copyright file="ListBranchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Branches;

/// <summary>
/// Lists the branches of the active tenant the caller may work in, through the grid engine.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListBranchesQuery(GridRequest Grid) : IQuery<GridResult<BranchDto>>;
