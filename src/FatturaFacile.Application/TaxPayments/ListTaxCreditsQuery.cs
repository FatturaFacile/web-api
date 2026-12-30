// <copyright file="ListTaxCreditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the tax credits, newest year first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTaxCreditsQuery(GridRequest Grid) : IRequest<GridResult<TaxCreditDto>>;
