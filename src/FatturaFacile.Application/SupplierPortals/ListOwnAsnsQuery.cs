// <copyright file="ListOwnAsnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Lists the supplier's shipping notices.
/// </summary>
/// <param name="Token">The portal session token.</param>
/// <param name="Status">The status filter.</param>
/// <param name="PurchaseOrderId">The order filter.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListOwnAsnsQuery(
    string? Token,
    string? Status,
    Guid? PurchaseOrderId,
    int? Page,
    int? PerPage) : IRequest<GridPagedResult<AsnDto>>;
