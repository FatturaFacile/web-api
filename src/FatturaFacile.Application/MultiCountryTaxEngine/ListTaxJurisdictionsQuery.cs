// <copyright file="ListTaxJurisdictionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Lists the active jurisdictions by country, with their active rates.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTaxJurisdictionsQuery(GridRequest Grid) : IRequest<GridResult<TaxJurisdictionDto>>;
