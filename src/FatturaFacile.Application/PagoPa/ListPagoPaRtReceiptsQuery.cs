// <copyright file="ListPagoPaRtReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Lists the telematic receipts (RT), newest payment first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPagoPaRtReceiptsQuery(GridRequest Grid) : IRequest<GridResult<PagoPaRtReceiptDto>>;
