// <copyright file="DeliveryNoteItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// A delivery note line as exposed by the API: the stored attributes with decimals as fixed-scale strings. A note that
/// does not show prices leaves the unit price and the tax rate out.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="DeliveryNoteId">The owning delivery note.</param>
/// <param name="SalesOrderItemId">The order line the quantity ships.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The shipped quantity, serialized with four decimals.</param>
/// <param name="UnitPrice">The unit price, serialized with four decimals; omitted when the note hides the prices.</param>
/// <param name="TaxRate">The VAT rate percentage, serialized with two decimals; omitted when the note hides the prices.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="DeletedAt">The deletion time, always empty for a visible row.</param>
/// <param name="InvoicedQuantity">The invoiced quantity, serialized with four decimals.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record DeliveryNoteItemDto(
    Guid Id,
    Guid DeliveryNoteId,
    Guid? SalesOrderItemId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? UnitPrice,
    [property: FixedScaleDecimal(2), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? TaxRate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    string? Uom,
    Guid? TenantId,
    DateTime? DeletedAt,
    [property: FixedScaleDecimal(4)] decimal InvoicedQuantity,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
