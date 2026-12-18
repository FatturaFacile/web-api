// <copyright file="ListLeaveTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Lists the leave types of the tenant by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListLeaveTypesQuery(GridRequest Grid) : IRequest<GridResult<LeaveTypeDto>>;
