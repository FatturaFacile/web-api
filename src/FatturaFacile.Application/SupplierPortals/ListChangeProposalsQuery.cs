// <copyright file="ListChangeProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The change proposals waiting for the buyers, newest first.</summary>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListChangeProposalsQuery(string? Status, Guid? SupplierId, Guid? PurchaseOrderId, int? Page, int? PerPage) : IRequest<GridPagedResult<ChangeProposalDto>>;
