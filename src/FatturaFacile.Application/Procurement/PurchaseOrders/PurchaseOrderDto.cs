// <copyright file="PurchaseOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Suppliers;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// A purchase order as the order resource of the procurement module shows it. Amounts and rates are decimal strings.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="PoNumber">The order number.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">The status.</param>
/// <param name="OrderType">The order type.</param>
/// <param name="OrderDate">The order date.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExchangeRate">The exchange rate (six decimals).</param>
/// <param name="NetAmount">The net amount (two decimals).</param>
/// <param name="TaxAmount">The tax amount (two decimals).</param>
/// <param name="TotalAmount">The total amount (two decimals).</param>
/// <param name="IsBudgetEncumbered">Whether the amount is committed on the budget.</param>
/// <param name="BudgetCommittedAmount">The committed amount (two decimals).</param>
/// <param name="IsLocked">Whether an approval locks the order.</param>
/// <param name="SupplierContractId">The agreement the order releases.</param>
/// <param name="PurchaseRequisitionId">The requisition the order was raised from.</param>
/// <param name="RfqId">The request for quotation the order was awarded from.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="WorkflowInstanceId">The approval workflow instance.</param>
/// <param name="SubmittedAt">When the order was submitted for approval.</param>
/// <param name="ApprovedAt">When the order was approved.</param>
/// <param name="ApprovedBy">Who approved the order.</param>
/// <param name="SentAt">When the order was sent to the supplier.</param>
/// <param name="SalesOrderId">The sales order of a dropshipment.</param>
/// <param name="IsDropship">Whether the order is delivered to the customer.</param>
/// <param name="SourceType">The kind of the source document.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="DispatchChannel">The dispatch channel.</param>
/// <param name="SupplierConfirmationNumber">The number of the supplier confirmation.</param>
/// <param name="ConfirmedAt">When the supplier confirmed the order.</param>
/// <param name="PromisedDeliveryDate">The delivery day the supplier promised.</param>
/// <param name="ExchangeRateDate">The day of the exchange rate.</param>
/// <param name="ExchangeRateSource">The source of the exchange rate.</param>
/// <param name="ReminderCount">The number of reminders sent.</param>
/// <param name="LastReminderAt">When the last reminder was sent.</param>
/// <param name="PaymentTermsCode">The payment terms code.</param>
/// <param name="Incoterms">The incoterm.</param>
/// <param name="ShippingAddress">The shipping address (an object or a list).</param>
/// <param name="Notes">The notes.</param>
/// <param name="Supplier">The supplier resource.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Receipts">The goods receipts of the order (without their lines).</param>
/// <param name="SourceRequisitionLinks">The requisition lines converted into the order.</param>
/// <param name="CreatedAt">When the order was created.</param>
/// <param name="UpdatedAt">When the order was last changed.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record PurchaseOrderDto(
    Guid Id,
    string PoNumber,
    Guid SupplierId,
    string Status,
    string OrderType,
    DateOnly OrderDate,
    DateOnly? ExpectedDeliveryDate,
    string Currency,
    string ExchangeRate,
    string NetAmount,
    string TaxAmount,
    string TotalAmount,
    bool IsBudgetEncumbered,
    string BudgetCommittedAmount,
    bool IsLocked,
    Guid? SupplierContractId,
    Guid? PurchaseRequisitionId,
    Guid? RfqId,
    Guid? CostCenterId,
    Guid? ProjectId,
    Guid? WorkflowInstanceId,
    DateTime? SubmittedAt,
    DateTime? ApprovedAt,
    Guid? ApprovedBy,
    DateTime? SentAt,
    Guid? SalesOrderId,
    bool IsDropship,
    string? SourceType,
    string? SourceId,
    string? DispatchChannel,
    string? SupplierConfirmationNumber,
    DateTime? ConfirmedAt,
    DateOnly? PromisedDeliveryDate,
    DateOnly? ExchangeRateDate,
    string? ExchangeRateSource,
    int ReminderCount,
    DateTime? LastReminderAt,
    string? PaymentTermsCode,
    string? Incoterms,
    JsonElement ShippingAddress,
    string? Notes,
    SupplierDto? Supplier,
    IReadOnlyList<PurchaseOrderLineDto> Lines,
    IReadOnlyList<PurchaseReceiptDto> Receipts,
    IReadOnlyList<PurchaseOrderSourceLinkDto> SourceRequisitionLinks,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
