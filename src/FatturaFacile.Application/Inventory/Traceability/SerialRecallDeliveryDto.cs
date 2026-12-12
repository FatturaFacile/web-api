// <copyright file="SerialRecallDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Where a serial number went: the delivery note it shipped on, the invoice that billed it and the customer that received it.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="CustomerVat">The VAT number of the customer.</param>
/// <param name="CustomerEmail">The e-mail address of the customer.</param>
/// <param name="DdtId">The delivery note.</param>
/// <param name="DdtNumber">The number of the delivery note.</param>
/// <param name="DdtDate">The date of the delivery note.</param>
/// <param name="DdtStatus">The status of the delivery note.</param>
/// <param name="InvoiceId">The invoice, if the serial number was billed.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
public sealed record SerialRecallDeliveryDto(
    Guid? CustomerId,
    string CustomerName,
    string? CustomerVat,
    string? CustomerEmail,
    Guid DdtId,
    string DdtNumber,
    DateOnly DdtDate,
    string DdtStatus,
    Guid? InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate);
