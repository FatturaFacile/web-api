// <copyright file="ListShortTimeCasesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the short-time work cases with their claims, latest start first.</summary>
/// <param name="Grid">The paging, sorting and filtering of the grid.</param>
public sealed record ListShortTimeCasesQuery(GridRequest Grid) : IRequest<GridResult<PayrollShortTimeCaseDto>>;
