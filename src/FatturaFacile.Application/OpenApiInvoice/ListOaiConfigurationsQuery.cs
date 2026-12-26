// <copyright file="ListOaiConfigurationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the configurations of the company, by country and name.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Country">The country.</param>
public sealed record ListOaiConfigurationsQuery(GridRequest Grid, string? Country) : IRequest<GridResult<OaiConfigurationDto>>;
