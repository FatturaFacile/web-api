// <copyright file="ListArubaEsitiQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the answers of the buyer, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListArubaEsitiQuery(GridRequest Grid) : IRequest<GridResult<ArubaEsitoDto>>;
