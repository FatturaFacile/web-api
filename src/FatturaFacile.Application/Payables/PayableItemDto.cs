// <copyright file="PayableItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A supplier open item in the contract of the web client (Laravel "AccountingPayablesPresenter::item"). The client names differ
/// from the domain ones: "in_batch" for "in_proposal", "xml_invoice", "qr_bill", "manual_bill" and "credit_note" for the
/// document type.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="SupplierIban">The IBAN to pay.</param>
/// <param name="DocumentType">The client document type.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="IssueDate">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OriginalAmount">The original amount.</param>
/// <param name="OpenAmount">The amount still to pay.</param>
/// <param name="Status">The client status.</param>
/// <param name="BlockReason">The reason of the hold, when held.</param>
/// <param name="BatchId">The payment run that reserves the item.</param>
/// <param name="Skonto">The cash discount terms, when the invoice has any.</param>
/// <param name="BlockHistory">The dispute and block history (the detail of an item only).</param>
public sealed record PayableItemDto(
    Guid Id,
    Guid SupplierId,
    string SupplierName,
    string? SupplierIban,
    string DocumentType,
    string DocumentNumber,
    DateOnly IssueDate,
    DateOnly DueDate,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal OriginalAmount,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    string Status,
    string? BlockReason,
    Guid? BatchId,
    PayableSkontoDto? Skonto,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PayableBlockHistoryDto>? BlockHistory = null);
