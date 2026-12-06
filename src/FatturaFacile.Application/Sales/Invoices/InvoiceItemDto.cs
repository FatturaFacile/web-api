// <copyright file="InvoiceItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// An invoice line as exposed by the API (Laravel "InvoiceItemResource" plus the order, delivery note and deduction
/// links): the stored attributes with decimals as fixed-scale strings.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity, serialized with four decimals.</param>
/// <param name="UnitPrice">The unit price, serialized with four decimals.</param>
/// <param name="TaxRate">The VAT rate, serialized with two decimals.</param>
/// <param name="PaCig">The CIG of the public administration.</param>
/// <param name="PaCup">The CUP of the public administration.</param>
/// <param name="NsoOrderLineId">The NSO order line.</param>
/// <param name="DiscountPercentage">The discount, serialized with two decimals.</param>
/// <param name="LineTotal">The net amount, serialized with two decimals.</param>
/// <param name="TaricCode">The TARIC code.</param>
/// <param name="CountryOfOrigin">The country of origin.</param>
/// <param name="OriginType">The customs origin type.</param>
/// <param name="MadeInLabel">The made-in label.</param>
/// <param name="CompetenceStartDate">The first day of the period of the line.</param>
/// <param name="CompetenceEndDate">The last day of the period of the line.</param>
/// <param name="SalesOrderItemId">The order line the line bills.</param>
/// <param name="DeliveryNoteItemId">The delivery note line the line bills.</param>
/// <param name="DeductedInvoiceItemId">The down-payment line the line deducts.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
public sealed record InvoiceItemDto(
    Guid Id,
    Guid InvoiceId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    string? PaCig,
    string? PaCup,
    string? NsoOrderLineId,
    [property: FixedScaleDecimal(2)] decimal DiscountPercentage,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    string? TaricCode,
    string? CountryOfOrigin,
    string? OriginType,
    string? MadeInLabel,
    DateOnly? CompetenceStartDate,
    DateOnly? CompetenceEndDate,
    Guid? SalesOrderItemId,
    Guid? DeliveryNoteItemId,
    Guid? DeductedInvoiceItemId,
    string Uom,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
