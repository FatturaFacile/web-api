// <copyright file="ListShiftSequencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Lists the shift sequences with their assignments, by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListShiftSequencesQuery(GridRequest Grid) : IRequest<GridResult<ShiftSequenceDto>>;
