// <copyright file="ListPurchaseDraftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list purchase drafts query.</summary>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListPurchaseDraftsQuery(int? Page, int? PerPage) : IRequest<GridPagedResult<PurchaseDraftDto>>;
