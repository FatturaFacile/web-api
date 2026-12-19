// <copyright file="ListMySwapsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the swaps the signed-in employee requested, those offered to the employee and the broadcasts waiting for a colleague.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep, or null.</param>
public sealed record ListMySwapsQuery(GridRequest Grid, string? Status) : IRequest<GridResult<RosterSwapDto>>;
