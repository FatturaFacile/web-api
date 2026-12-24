// <copyright file="ListTaxMatrixRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Lists the active rules, shared and of the company, by priority.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTaxMatrixRulesQuery(GridRequest Grid) : IRequest<GridResult<TaxMatrixRuleDto>>;
