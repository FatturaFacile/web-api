// <copyright file="ListGoodsReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the goods receipts, latest received first (the grid protocol and the order filter).
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="PurchaseOrderId">Only the receipts of this order, or <see langword="null"/>.</param>
public sealed record ListGoodsReceiptsQuery(GridRequest Grid, Guid? PurchaseOrderId = null) : IQuery<GridResult<PurchaseReceiptDto>>;
