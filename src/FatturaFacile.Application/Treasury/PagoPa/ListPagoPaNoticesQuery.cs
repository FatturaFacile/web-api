// <copyright file="ListPagoPaNoticesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Lists the pagoPA notices of the tenant, newest first, optionally by status.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status to keep, as it was sent.</param>
public sealed record ListPagoPaNoticesQuery(GridRequest Grid, string? Status) : IQuery<GridResult<PagoPaNoticeDto>>;
