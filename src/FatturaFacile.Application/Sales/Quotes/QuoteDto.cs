// <copyright file="QuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// A quote as exposed by the API (Laravel "QuoteResource"): every stored column except "deleted_at" and the signature
/// image, with decimals as fixed-scale strings, plus the contact summary and, when loaded, the lines.
/// </summary>
/// <param name="Id">The quote identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="ContactId">The customer contact.</param>
/// <param name="QuoteNumber">The number taken from the quote series.</param>
/// <param name="Date">The document date.</param>
/// <param name="ValidUntil">The last day the quote is valid.</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="TotalNet">The net total, serialized with two decimals.</param>
/// <param name="TotalTax">The total VAT, serialized with two decimals.</param>
/// <param name="TotalGross">The grand total, serialized with two decimals.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CustomText">The custom text.</param>
/// <param name="SignedAt">The signing time.</param>
/// <param name="SignedBy">The signer.</param>
/// <param name="Subtotal">The total before discounts and taxes, serialized with two decimals.</param>
/// <param name="DiscountAmount">The total discount, serialized with two decimals.</param>
/// <param name="DiscountPolicyId">The discount policy.</param>
/// <param name="PriceListId">The price list.</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="ShippingTerms">The shipping terms.</param>
/// <param name="RevisionNumber">The revision number.</param>
/// <param name="WorkflowInstanceId">The approval workflow instance.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="ApprovedBy">The approving user.</param>
/// <param name="ApprovedAt">The approval time.</param>
/// <param name="ConvertedToOrderId">The sales order created from the quote.</param>
/// <param name="RevisionOfQuoteId">The quote this revision replaces.</param>
/// <param name="SupersededAt">The time a newer revision replaced the quote.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="QuoteGroupUuid">The identifier shared by every revision.</param>
/// <param name="IsCurrentRevision">Whether this is the latest revision.</param>
/// <param name="RevisionNotes">The reason of the revision.</param>
/// <param name="AllowOptionalSelection">Whether the customer may choose among the optional lines.</param>
/// <param name="Locale">The locale the document is frozen in.</param>
/// <param name="PrintTemplateId">The print template.</param>
/// <param name="Contact">The customer summary, omitted when it is not loaded.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
public sealed record QuoteDto(
    Guid Id,
    Guid? TenantId,
    Guid ContactId,
    string QuoteNumber,
    DateOnly Date,
    DateOnly? ValidUntil,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    string Status,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    string? CustomText,
    DateTime? SignedAt,
    string? SignedBy,
    [property: FixedScaleDecimal(2)] decimal Subtotal,
    [property: FixedScaleDecimal(2)] decimal DiscountAmount,
    Guid? DiscountPolicyId,
    Guid? PriceListId,
    string? PaymentTerms,
    string? ShippingTerms,
    int RevisionNumber,
    Guid? WorkflowInstanceId,
    Guid? CreatedBy,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    Guid? ConvertedToOrderId,
    Guid? RevisionOfQuoteId,
    DateTime? SupersededAt,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    Guid? QuoteGroupUuid,
    bool IsCurrentRevision,
    string? RevisionNotes,
    bool AllowOptionalSelection,
    string? Locale,
    Guid? PrintTemplateId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] QuoteContactDto? Contact = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<QuoteItemDto>? Items = null);
