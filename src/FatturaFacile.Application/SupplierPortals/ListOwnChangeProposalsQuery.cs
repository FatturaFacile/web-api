// <copyright file="ListOwnChangeProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The change proposals of the supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="Status">The status.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListOwnChangeProposalsQuery(string? Token, string? Status, Guid? PurchaseOrderId, int? Page, int? PerPage) : IRequest<GridPagedResult<ChangeProposalDto>>;
