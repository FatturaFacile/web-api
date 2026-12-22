// <copyright file="ListPagoPaFdrFlowsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Lists the flows of the settlement, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPagoPaFdrFlowsQuery(GridRequest Grid) : IRequest<GridResult<PagoPaFdrFlowDto>>;
