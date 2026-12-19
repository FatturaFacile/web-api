// <copyright file="ListPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the leave entitlement policies by country, leave type and code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Country">The country to keep, or null.</param>
/// <param name="LeaveType">The leave type code to keep, or null.</param>
public sealed record ListPoliciesQuery(GridRequest Grid, string? Country, string? LeaveType) : IRequest<GridResult<LmPolicyDto>>;
