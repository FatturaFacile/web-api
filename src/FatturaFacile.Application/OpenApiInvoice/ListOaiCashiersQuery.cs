// <copyright file="ListOaiCashiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the cashiers of the company by name.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
public sealed record ListOaiCashiersQuery(GridRequest Grid) : IRequest<GridResult<OaiCashierDto>>;
