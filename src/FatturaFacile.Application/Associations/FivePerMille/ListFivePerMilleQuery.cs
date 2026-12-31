// <copyright file="ListFivePerMilleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Lists the allocations of the 5x1000.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListFivePerMilleQuery(
    GridRequest Grid) : IRequest<GridResult<FivePerMilleAllocationDto>>;
