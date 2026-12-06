// <copyright file="SalesOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// A sales order as exposed by the API (Laravel "SalesOrderResource"): the stored columns of this API except
/// "deleted_at", with decimals as fixed-scale strings, plus the contact summary, the active credit holds and, when
/// loaded, the lines or their count.
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="ContactId">The customer contact.</param>
/// <param name="QuoteId">The quote the order was created from.</param>
/// <param name="OrderNumber">The number taken from the order series.</param>
/// <param name="Date">The document date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="TotalNet">The net total, serialized with two decimals.</param>
/// <param name="TotalTax">The total VAT, serialized with two decimals.</param>
/// <param name="TotalGross">The grand total, serialized with two decimals.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="Subtotal">The total before discounts and taxes, serialized with two decimals.</param>
/// <param name="DiscountAmount">The total discount, serialized with two decimals.</param>
/// <param name="DiscountPolicyId">The discount policy.</param>
/// <param name="PriceListId">The price list.</param>
/// <param name="CustomerAgreementId">The customer agreement.</param>
/// <param name="SalesRepId">The sales representative.</param>
/// <param name="WorkflowInstanceId">The approval workflow instance.</param>
/// <param name="CreditStatus">The credit check outcome.</param>
/// <param name="CreditHoldReason">The reason of a credit hold.</param>
/// <param name="InventoryStatus">The stock reservation status.</param>
/// <param name="FulfillmentStatus">The delivery progress.</param>
/// <param name="BillingStatus">The invoicing progress.</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="ShippingMethod">The shipping method.</param>
/// <param name="ShippingAddress">The shipping address.</param>
/// <param name="BillingAddress">The billing address.</param>
/// <param name="ConfirmedAt">The confirmation time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="ApprovedBy">The approving user.</param>
/// <param name="ApprovedAt">The approval time.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="Incoterm">The Incoterm.</param>
/// <param name="IncotermPlace">The place the Incoterm refers to.</param>
/// <param name="CreditHoldId">The first active credit hold of the order.</param>
/// <param name="Contact">The customer summary, omitted when it is not loaded.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
/// <param name="ItemsCount">The number of lines, only present in the list.</param>
public sealed record SalesOrderDto(
    Guid Id,
    Guid? TenantId,
    Guid ContactId,
    Guid? QuoteId,
    string OrderNumber,
    DateOnly Date,
    DateOnly? DueDate,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    string Status,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    [property: FixedScaleDecimal(2)] decimal Subtotal,
    [property: FixedScaleDecimal(2)] decimal DiscountAmount,
    Guid? DiscountPolicyId,
    Guid? PriceListId,
    Guid? CustomerAgreementId,
    Guid? SalesRepId,
    Guid? WorkflowInstanceId,
    string CreditStatus,
    string? CreditHoldReason,
    string InventoryStatus,
    string FulfillmentStatus,
    string BillingStatus,
    string? PaymentTerms,
    string? ShippingMethod,
    string? ShippingAddress,
    string? BillingAddress,
    DateTime? ConfirmedAt,
    Guid? CreatedBy,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    string? Incoterm,
    string? IncotermPlace,
    Guid? CreditHoldId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SalesOrderContactDto? Contact = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<SalesOrderItemDto>? Items = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? ItemsCount = null)
{
    /// <summary>
    /// Gets the active holds of the order.
    /// </summary>
    public IReadOnlyList<SalesOrderHoldDto> Holds { get; init; } = [];

    /// <summary>
    /// Gets the type of the order ("standard", or "call_off" for an order released against a blanket agreement).
    /// </summary>
    public string OrderType { get; init; } = "standard";

    /// <summary>
    /// Gets the blanket agreement a call-off order was released against.
    /// </summary>
    public Guid? BlanketAgreementId { get; init; }

    /// <summary>
    /// Gets the warehouse stated by a call-off release.
    /// </summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>
    /// Gets the delivery date requested by a call-off release.
    /// </summary>
    public DateOnly? RequestedDeliveryDate { get; init; }
}
