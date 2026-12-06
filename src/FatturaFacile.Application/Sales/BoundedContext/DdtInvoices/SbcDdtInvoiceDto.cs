// <copyright file="SbcDdtInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;

/// <summary>
/// A DDT, invoice or credit note, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="SalesOrderId">The sales order identifier.</param>
/// <param name="RelatedDocumentId">The related document identifier.</param>
/// <param name="DocumentKind">The document kind.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="SdiDocType">The SDI doc type.</param>
/// <param name="QrBillReference">The QR bill reference.</param>
/// <param name="GroupedDdtNumbers">The grouped DDT numbers.</param>
/// <param name="IsDropShipping">The is drop shipping.</param>
/// <param name="DropShipSupplierName">The drop ship supplier name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalTax">The total tax.</param>
/// <param name="TotalGross">The total gross.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcDdtInvoiceDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? SalesOrderId,
    Guid? RelatedDocumentId,
    string DocumentKind,
    string DocumentNumber,
    string? SdiDocType,
    string? QrBillReference,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? GroupedDdtNumbers,
    bool IsDropShipping,
    string? DropShipSupplierName,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    DateOnly IssueDate,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
