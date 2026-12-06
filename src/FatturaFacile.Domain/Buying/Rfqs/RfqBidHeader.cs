// <copyright file="RfqBidHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The header values of a supplier bid.
/// </summary>
/// <param name="QuoteReference">The supplier quote reference.</param>
/// <param name="QuoteDate">The quote date.</param>
/// <param name="ValidUntil">The validity limit.</param>
/// <param name="Currency">The bid currency.</param>
/// <param name="ExchangeRateToRfq">The rate into the RFQ currency.</param>
/// <param name="PaymentTermsDays">The payment terms.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="ShippingCost">The shipping cost.</param>
/// <param name="CustomsDutyPercent">The customs duty percentage.</param>
/// <param name="InsuranceCost">The insurance cost.</param>
/// <param name="OtherLandedCharges">The other landed charges.</param>
/// <param name="LeadTimeDays">The longest lead time.</param>
/// <param name="Status">The bid status.</param>
/// <param name="Notes">The general notes.</param>
/// <param name="IpAddress">The submitting client address.</param>
/// <param name="UserAgent">The submitting client user agent.</param>
/// <param name="SubmittedAt">The submission instant, for a final submission.</param>
public sealed record RfqBidHeader(
    string? QuoteReference,
    DateOnly QuoteDate,
    DateOnly? ValidUntil,
    string Currency,
    decimal ExchangeRateToRfq,
    int PaymentTermsDays,
    string? Incoterms,
    decimal ShippingCost,
    decimal CustomsDutyPercent,
    decimal InsuranceCost,
    decimal OtherLandedCharges,
    int? LeadTimeDays,
    string Status,
    string? Notes,
    string? IpAddress,
    string? UserAgent,
    DateTime? SubmittedAt);
