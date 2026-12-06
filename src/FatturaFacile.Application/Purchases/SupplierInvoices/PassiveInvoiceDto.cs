// <copyright file="PassiveInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// A document received from a supplier as exposed by the API (Laravel "CatalogResource" of a "PassiveInvoice": every stored
/// column except "deleted_at" and the raw FatturaPA file, with decimals as fixed-scale strings), plus the supplier name.
/// </summary>
/// <param name="Id">The document identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="InvoiceNumber">The number the supplier gave the document.</param>
/// <param name="Date">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="TotalAmount">The total including VAT.</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="SdiLotId">The SDI lot identifier.</param>
/// <param name="IsReconciled">Whether the document was reconciled with the bank.</param>
/// <param name="QrRawPayload">The raw payload of the scanned Swiss QR-bill.</param>
/// <param name="DocumentType">The FatturaPA document type.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The total VAT.</param>
/// <param name="SplitPaymentTaxAmount">The VAT paid under split payment.</param>
/// <param name="StampDutyAmount">The stamp duty.</param>
/// <param name="WithholdingTaxAmount">The total withholding tax.</param>
/// <param name="Withholdings">The withholdings, as the JSON array stored with the document.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="TotalPaid">The amount paid so far.</param>
/// <param name="DocumentHash">The hash that identifies the document.</param>
/// <param name="SdiFileName">The name of the SDI file.</param>
/// <param name="GlJournalEntryId">The ledger entry that posted the document.</param>
/// <param name="ExchangeRate">The exchange rate to the accounting currency.</param>
/// <param name="DeclarationOfIntentId">The declaration of intent covering the document.</param>
/// <param name="CostAccountId">The cost account.</param>
/// <param name="CostAccountSource">Where the cost account comes from.</param>
/// <param name="ApprovalStatus">The approval status.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ApprovalWorkflowInstanceId">The approval workflow instance.</param>
/// <param name="ApprovalSubmittedBy">The user who submitted the document for approval.</param>
/// <param name="ApprovalDecidedAt">The time the approval was decided.</param>
/// <param name="PurchaseOrderId">The purchase order the document was matched to.</param>
/// <param name="MatchStatus">The outcome of the three-way match.</param>
/// <param name="ApprovalStatusBeforeBlock">The approval status before the match blocked the document.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="SupplierName">The company name of the supplier, or its first and last name.</param>
public sealed record PassiveInvoiceDto(
    Guid Id,
    Guid? TenantId,
    Guid SupplierId,
    string InvoiceNumber,
    DateOnly Date,
    DateOnly? DueDate,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    string Currency,
    string? SdiLotId,
    bool IsReconciled,
    string? QrRawPayload,
    string DocumentType,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal SplitPaymentTaxAmount,
    [property: FixedScaleDecimal(2)] decimal StampDutyAmount,
    [property: FixedScaleDecimal(2)] decimal WithholdingTaxAmount,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? Withholdings,
    string PaymentStatus,
    [property: FixedScaleDecimal(2)] decimal TotalPaid,
    string? DocumentHash,
    string? SdiFileName,
    Guid? GlJournalEntryId,
    [property: FixedScaleDecimal(6)] decimal? ExchangeRate,
    Guid? DeclarationOfIntentId,
    Guid? CostAccountId,
    string? CostAccountSource,
    string ApprovalStatus,
    Guid? CostCenterId,
    Guid? ApprovalWorkflowInstanceId,
    Guid? ApprovalSubmittedBy,
    DateTime? ApprovalDecidedAt,
    Guid? PurchaseOrderId,
    string? MatchStatus,
    string? ApprovalStatusBeforeBlock,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    string? SupplierName = null);
