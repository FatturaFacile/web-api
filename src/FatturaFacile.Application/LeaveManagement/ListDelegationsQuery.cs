// <copyright file="ListDelegationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the approval delegations, newest period first: the own ones, or all of them for a manager.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListDelegationsQuery(GridRequest Grid) : IRequest<GridResult<LmDelegationDto>>;
