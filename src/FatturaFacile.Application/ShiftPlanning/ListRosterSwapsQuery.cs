// <copyright file="ListRosterSwapsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the swap requests of the company for the manager.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep, or null.</param>
public sealed record ListRosterSwapsQuery(GridRequest Grid, string? Status) : IRequest<GridResult<RosterSwapDto>>;
