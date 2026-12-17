// <copyright file="ListDepartmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Lists the departments of the tenant by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListDepartmentsQuery(GridRequest Grid) : IRequest<GridResult<DepartmentDto>>;
