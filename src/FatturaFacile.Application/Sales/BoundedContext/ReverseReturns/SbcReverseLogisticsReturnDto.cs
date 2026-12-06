// <copyright file="SbcReverseLogisticsReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;

/// <summary>
/// A reverse logistics return, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="OriginalInvoiceId">The original invoice identifier.</param>
/// <param name="CreditNoteDocumentId">The credit note document identifier.</param>
/// <param name="RmaNumber">The RMA number.</param>
/// <param name="ReturnReason">The return reason.</param>
/// <param name="IsAdvanceCrossShipping">The is advance cross shipping.</param>
/// <param name="ReplacementShipmentRef">The replacement shipment ref.</param>
/// <param name="BStockGrade">The b stock grade.</param>
/// <param name="InventoryDisposition">The inventory disposition.</param>
/// <param name="OriginalInvoiceDate">The original invoice date.</param>
/// <param name="DaysSinceInvoice">The days since invoice.</param>
/// <param name="Art26Dpr63372VatRecoverable">The Art. 26 DPR 633 72 VAT recoverable.</param>
/// <param name="Art26ComplianceNote">The Art. 26 compliance note.</param>
/// <param name="ReturnNetAmount">The return net amount.</param>
/// <param name="ReturnVatAmount">The return VAT amount.</param>
/// <param name="CreditNoteGrossAmount">The credit note gross amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcReverseLogisticsReturnDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? OriginalInvoiceId,
    Guid? CreditNoteDocumentId,
    string RmaNumber,
    string ReturnReason,
    bool IsAdvanceCrossShipping,
    string? ReplacementShipmentRef,
    string BStockGrade,
    string InventoryDisposition,
    DateOnly? OriginalInvoiceDate,
    int DaysSinceInvoice,
    [property: JsonPropertyName("art26_dpr633_72_vat_recoverable")] bool Art26Dpr63372VatRecoverable,
    [property: JsonPropertyName("art26_compliance_note")] string? Art26ComplianceNote,
    [property: FixedScaleDecimal(2)] decimal ReturnNetAmount,
    [property: FixedScaleDecimal(2)] decimal ReturnVatAmount,
    [property: FixedScaleDecimal(2)] decimal CreditNoteGrossAmount,
    string Currency,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
