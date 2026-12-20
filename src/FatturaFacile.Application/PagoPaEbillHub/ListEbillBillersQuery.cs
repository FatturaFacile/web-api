// <copyright file="ListEbillBillersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Lists the biller profiles of the company, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEbillBillersQuery(GridRequest Grid) : IRequest<GridResult<EbillBillerDto>>;
