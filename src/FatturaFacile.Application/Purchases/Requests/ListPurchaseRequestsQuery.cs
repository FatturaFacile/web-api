// <copyright file="ListPurchaseRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.Requests;

/// <summary>
/// Lists the internal purchase requests ("GET /api/v1/purchases/requests"): newest request date first unless the grid sorts
/// differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListPurchaseRequestsQuery(GridRequest Grid) : IQuery<GridResult<PurchaseRequestDto>>;
