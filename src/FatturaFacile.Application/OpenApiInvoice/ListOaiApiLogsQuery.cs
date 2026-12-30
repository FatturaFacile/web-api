// <copyright file="ListOaiApiLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the recorded calls of the company, newest first.</summary>
/// <param name="Grid">The paging, sorting and filters.</param>
/// <param name="Success">Only successful or failed calls.</param>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">A part of the path.</param>
public sealed record ListOaiApiLogsQuery(GridRequest Grid, bool? Success, string? Method, string? Path) : IRequest<GridResult<OaiApiLogDto>>;
