// <copyright file="ListOaiEreportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the French reporting rows, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Kind">The kind.</param>
/// <param name="State">The state.</param>
/// <param name="FiscalId">The fiscal identifier.</param>
public sealed record ListOaiEreportsQuery(GridRequest Grid, string? Kind, string? State, string? FiscalId) : IRequest<GridResult<OaiEreportDto>>;
