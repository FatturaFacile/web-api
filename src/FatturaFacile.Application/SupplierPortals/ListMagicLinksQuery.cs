// <copyright file="ListMagicLinksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists access links.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Status">active, redeemed, revoked or expired.</param>
public sealed record ListMagicLinksQuery(Guid? SupplierId, int? Page, int? PerPage, string? Status = null) : IRequest<GridPagedResult<MagicLinkDto>>;
