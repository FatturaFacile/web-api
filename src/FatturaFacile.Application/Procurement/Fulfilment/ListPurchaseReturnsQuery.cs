// <copyright file="ListPurchaseReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the purchase returns, latest return date first (the grid protocol).
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPurchaseReturnsQuery(GridRequest Grid) : IQuery<GridResult<PurchaseReturnDto>>;
