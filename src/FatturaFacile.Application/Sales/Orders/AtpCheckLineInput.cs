// <copyright file="AtpCheckLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// A candidate line of an ATP/CTP check request body, before validation: a missing mandatory value is reported by the
/// validator.
/// </summary>
/// <param name="ProductId">The product to promise.</param>
/// <param name="Quantity">The requested quantity (greater than zero).</param>
/// <param name="WarehouseId">The warehouse of the line, which wins over the warehouse of the request.</param>
/// <param name="RequestedDate">The delivery date requested by the customer.</param>
public sealed record AtpCheckLineInput(Guid? ProductId, decimal? Quantity, Guid? WarehouseId, DateOnly? RequestedDate);
