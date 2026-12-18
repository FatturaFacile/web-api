// <copyright file="ListLeaveRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Lists the leave requests, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListLeaveRequestsQuery(GridRequest Grid) : IRequest<GridResult<LeaveRequestDto>>;
