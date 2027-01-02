// <copyright file="ListAsnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Lists the incoming shipping notices; drafts are never listed.
/// </summary>
/// <param name="Status">The status filter.</param>
/// <param name="SupplierId">The supplier filter.</param>
/// <param name="PurchaseOrderId">The order filter.</param>
/// <param name="Ddt">Part of the delivery note number.</param>
/// <param name="Sscc">The code of a logistic unit.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListAsnsQuery(
    string? Status,
    Guid? SupplierId,
    Guid? PurchaseOrderId,
    string? Ddt,
    string? Sscc,
    int? Page,
    int? PerPage) : IRequest<GridPagedResult<AsnDto>>;
