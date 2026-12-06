// <copyright file="RfqBidDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A supplier bid as the API shows it (Laravel "SupplierBidResource", unredacted shape).
/// </summary>
/// <param name="Id">The bid identifier.</param>
/// <param name="RfqId">The RFQ.</param>
/// <param name="InvitationId">The invitation.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierQuoteReference">The supplier quote reference.</param>
/// <param name="QuoteReference">The supplier quote reference (alias).</param>
/// <param name="QuoteDate">The quote day.</param>
/// <param name="ValidUntil">The validity limit.</param>
/// <param name="CurrencyCode">The bid currency.</param>
/// <param name="Currency">The bid currency (alias).</param>
/// <param name="ExchangeRateToRfq">The rate into the RFQ currency.</param>
/// <param name="PaymentTermsDays">The payment terms in days.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="ShippingCost">The shipping cost.</param>
/// <param name="CustomsDutyPercent">The customs duty percentage.</param>
/// <param name="InsuranceCost">The insurance cost.</param>
/// <param name="OtherLandedCharges">The other landed charges.</param>
/// <param name="FinancingCost">The financing cost.</param>
/// <param name="TotalCostOfOwnership">The total cost of ownership.</param>
/// <param name="LeadTimeDays">The longest lead time.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalAmount">The rounded net total.</param>
/// <param name="TotalNetAmount">The net total.</param>
/// <param name="TotalLandedCost">The landed cost.</param>
/// <param name="WeightedOverallScore">The weighted overall score.</param>
/// <param name="GeneralNotes">The general notes.</param>
/// <param name="QuoteAttachmentFileName">The attached quote file name.</param>
/// <param name="SubmittedAt">When the bid was submitted.</param>
/// <param name="IsRedacted">Always false for this shape.</param>
/// <param name="Lines">The bid lines (absent when they were not loaded).</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record RfqBidDto(
    Guid Id,
    Guid RfqId,
    Guid InvitationId,
    Guid SupplierId,
    string? SupplierName,
    string? SupplierQuoteReference,
    string? QuoteReference,
    DateOnly QuoteDate,
    DateOnly? ValidUntil,
    string CurrencyCode,
    string Currency,
    string ExchangeRateToRfq,
    int PaymentTermsDays,
    string? Incoterms,
    string ShippingCost,
    string CustomsDutyPercent,
    string InsuranceCost,
    string OtherLandedCharges,
    string FinancingCost,
    string TotalCostOfOwnership,
    int? LeadTimeDays,
    string Status,
    string TotalAmount,
    string TotalNetAmount,
    string TotalLandedCost,
    string? WeightedOverallScore,
    string? GeneralNotes,
    string? QuoteAttachmentFileName,
    DateTime? SubmittedAt,
    bool IsRedacted,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqBidLineDto>? Lines);
