// <copyright file="ListPagoPaConfigsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Lists the PagoPA configurations of the company, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPagoPaConfigsQuery(GridRequest Grid) : IRequest<GridResult<PagoPaConfigDto>>;
