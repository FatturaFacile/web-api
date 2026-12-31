// <copyright file="ListRetailTerminalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the tills.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRetailTerminalsQuery(GridRequest Grid) : IRequest<GridResult<RetailTerminalDto>>;
