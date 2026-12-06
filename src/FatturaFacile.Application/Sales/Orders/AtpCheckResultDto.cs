// <copyright file="AtpCheckResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The ATP/CTP answer for one candidate line (Laravel "AtpCtpCalculationService::check").
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="WarehouseId">The warehouse the line was checked against, when any.</param>
/// <param name="RequestedQuantity">The requested quantity.</param>
/// <param name="AvailableNowQty">The quantity available now.</param>
/// <param name="ShortageQty">The quantity that is not available now.</param>
/// <param name="EarliestAtpDate">The earliest date the whole quantity is available, when any.</param>
/// <param name="CtpEstimatedDate">The capable-to-promise date of a manufactured product, when any.</param>
/// <param name="AtpStatus">The promise status (see <see cref="AtpWireValues"/>).</param>
/// <param name="FulfillmentSuggestion">The suggested fulfillment (see <see cref="AtpWireValues"/>).</param>
/// <param name="StockRelevant">Whether the product has inventory tracking.</param>
public sealed record AtpCheckResultDto(
    Guid ProductId,
    Guid? WarehouseId,
    decimal RequestedQuantity,
    decimal AvailableNowQty,
    decimal ShortageQty,
    DateOnly? EarliestAtpDate,
    DateOnly? CtpEstimatedDate,
    string AtpStatus,
    string FulfillmentSuggestion,
    bool StockRelevant);
