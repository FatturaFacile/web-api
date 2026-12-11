// <copyright file="LotRecallDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A delivery of an affected lot to a customer (always empty for now).
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="CustomerVat">The VAT number of the customer.</param>
/// <param name="CustomerEmail">The e-mail of the customer.</param>
/// <param name="DdtId">The delivery note.</param>
/// <param name="DdtNumber">The number of the delivery note.</param>
/// <param name="DdtDate">The date of the delivery note.</param>
/// <param name="DdtStatus">The status of the delivery note.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumbers">The serial numbers delivered.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="QuantityDelivered">The quantity delivered.</param>
public sealed record LotRecallDeliveryDto(
    Guid CustomerId,
    string CustomerName,
    string? CustomerVat,
    string? CustomerEmail,
    Guid DdtId,
    string DdtNumber,
    DateOnly DdtDate,
    string? DdtStatus,
    Guid? InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    Guid LotId,
    string LotNumber,
    IReadOnlyList<string> SerialNumbers,
    string? Sku,
    string? ItemName,
    decimal QuantityDelivered);
