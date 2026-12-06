// <copyright file="SbcFrameworkOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Orders;

/// <summary>
/// A framework or sales order, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="FrameworkOrderId">The framework order identifier.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="QuoteId">The quote identifier.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="OrderKind">The order kind.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CeilingAmount">The ceiling amount.</param>
/// <param name="ReleasedAmount">The released amount.</param>
/// <param name="RemainingCeiling">The remaining ceiling.</param>
/// <param name="ValidFrom">The valid from.</param>
/// <param name="ValidTo">The valid to.</param>
/// <param name="AtpQty">The ATP quantity.</param>
/// <param name="CtpQty">The CTP quantity.</param>
/// <param name="RequestedQty">The requested quantity.</param>
/// <param name="ReservedStockQty">The reserved stock quantity.</param>
/// <param name="ShippedQty">The shipped quantity.</param>
/// <param name="BackorderQty">The backorder quantity.</param>
/// <param name="TotalAmount">The total amount.</param>
/// <param name="FulfillmentStatus">The fulfillment status.</param>
/// <param name="Lines">The lines.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcFrameworkOrderDto(
    Guid Id,
    Guid? TenantId,
    Guid? FrameworkOrderId,
    Guid? DossierId,
    Guid? QuoteId,
    string OrderNumber,
    string OrderKind,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal CeilingAmount,
    [property: FixedScaleDecimal(2)] decimal ReleasedAmount,
    [property: FixedScaleDecimal(2)] decimal RemainingCeiling,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    [property: FixedScaleDecimal(3)] decimal AtpQty,
    [property: FixedScaleDecimal(3)] decimal CtpQty,
    [property: FixedScaleDecimal(3)] decimal RequestedQty,
    [property: FixedScaleDecimal(3)] decimal ReservedStockQty,
    [property: FixedScaleDecimal(3)] decimal ShippedQty,
    [property: FixedScaleDecimal(3)] decimal BackorderQty,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    string FulfillmentStatus,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Lines,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
