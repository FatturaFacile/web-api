// <copyright file="ListShiftTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Lists the shift types of the company and the shared ones, by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListShiftTypesQuery(GridRequest Grid) : IRequest<GridResult<ShiftTypeDto>>;
