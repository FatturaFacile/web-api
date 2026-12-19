// <copyright file="ListFamilyAllowanceRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the family allowance rates by canton, latest validity first: the shared rows and the ones of the company.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListFamilyAllowanceRatesQuery(GridRequest Grid) : IRequest<GridResult<PayrollFamilyAllowanceRateDto>>;
