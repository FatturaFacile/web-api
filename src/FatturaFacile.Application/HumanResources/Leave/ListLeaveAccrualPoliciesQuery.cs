// <copyright file="ListLeaveAccrualPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Lists the accrual policies of the tenant by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListLeaveAccrualPoliciesQuery(GridRequest Grid) : IRequest<GridResult<LeaveAccrualPolicyDto>>;
