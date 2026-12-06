// <copyright file="ListDropshipmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Lists the dropshipments, newest first.
/// </summary>
/// <param name="Grid">The grid request (page, per page, sort and filters).</param>
/// <param name="Status">The status filter, or <see langword="null"/>.</param>
/// <param name="SalesOrderId">The sales order filter, or <see langword="null"/>.</param>
public sealed record ListDropshipmentsQuery(GridRequest Grid, string? Status = null, string? SalesOrderId = null)
    : IQuery<GridResult<DropshipmentDto>>;
