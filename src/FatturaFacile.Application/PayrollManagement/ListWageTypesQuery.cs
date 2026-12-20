// <copyright file="ListWageTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the wage types of the company.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWageTypesQuery(GridRequest Grid) : IRequest<GridResult<PayrollWageTypeDto>>;
