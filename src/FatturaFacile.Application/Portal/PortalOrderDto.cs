// <copyright file="PortalOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal sales order representation (Laravel "PortalOrderResource").
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="Date">The order date.</param>
/// <param name="DueDate">The due date, if any.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="Items">The order lines, when loaded.</param>
/// <param name="Shipments">The linked delivery notes, when loaded.</param>
public sealed record PortalOrderDto(
    Guid Id,
    string OrderNumber,
    DateOnly Date,
    DateOnly? DueDate,
    string Currency,
    decimal TotalNet,
    decimal TotalTax,
    decimal TotalGross,
    string Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PortalOrderItemDto>? Items = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PortalDeliveryNoteDto>? Shipments = null);
