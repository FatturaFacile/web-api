// <copyright file="ListProceduresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Lists the procedures by code and version.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Code">The code filter.</param>
/// <param name="Effective">Whether only the approved versions are listed.</param>
public sealed record ListProceduresQuery(GridRequest Grid, string? Status, string? Code, bool Effective) : IRequest<GridResult<ProcedureDto>>;
