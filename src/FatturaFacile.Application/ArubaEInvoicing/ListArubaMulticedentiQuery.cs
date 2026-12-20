// <copyright file="ListArubaMulticedentiQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the companies managed through the Aruba account.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListArubaMulticedentiQuery(GridRequest Grid) : IRequest<GridResult<ArubaMulticedenteDto>>;
