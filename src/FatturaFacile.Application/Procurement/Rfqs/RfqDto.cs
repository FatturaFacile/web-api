// <copyright file="RfqDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A request for quotation as the API shows it (Laravel "RfqResource"). The members marked as "loaded on demand" are left
/// out of the answer when the endpoint does not load them.
/// </summary>
/// <param name="Id">The RFQ identifier.</param>
/// <param name="RfqNumber">The RFQ number.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="Status">The status.</param>
/// <param name="PurchaseRequisitionId">The source requisition.</param>
/// <param name="IssueDate">The issue day.</param>
/// <param name="ResponseDeadline">The response deadline day.</param>
/// <param name="SubmissionDeadline">The submission deadline instant.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery day.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CurrencyCode">The currency (alias).</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="EvaluationWeights">The evaluation weights.</param>
/// <param name="SealedBidding">Whether the bidding is sealed.</param>
/// <param name="IsSealed">Whether the bids are hidden right now.</param>
/// <param name="BuyerUserId">The buyer.</param>
/// <param name="BuyerName">The buyer name (loaded on demand).</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="AwardMode">The award mode.</param>
/// <param name="AwardedSupplierId">The single winning supplier.</param>
/// <param name="AwardedQuoteId">The single winning bid.</param>
/// <param name="PurchaseOrderId">The single generated purchase order.</param>
/// <param name="AwardedAt">When it was awarded.</param>
/// <param name="AwardedByUserId">Who awarded it.</param>
/// <param name="Notes">The notes.</param>
/// <param name="LinesCount">The number of lines (loaded on demand).</param>
/// <param name="InvitedCount">The number of invitations (loaded on demand).</param>
/// <param name="BidsReceivedCount">The number of bids received.</param>
/// <param name="Lines">The lines (loaded on demand).</param>
/// <param name="Attachments">The attachments (loaded on demand).</param>
/// <param name="Suppliers">The invitations under the "suppliers" name (loaded on demand).</param>
/// <param name="Invitations">The invitations (loaded on demand).</param>
/// <param name="Bids">The bids, redacted while the bidding is sealed (loaded on demand).</param>
/// <param name="Quotes">The bids under the "quotes" name (loaded on demand).</param>
/// <param name="SourceRequisitionLinks">The requisition lines converted into this RFQ (loaded on demand).</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record RfqDto(
    Guid Id,
    string RfqNumber,
    string Title,
    string? Description,
    string Status,
    Guid? PurchaseRequisitionId,
    DateOnly? IssueDate,
    DateOnly ResponseDeadline,
    DateTime SubmissionDeadline,
    DateOnly? ExpectedDeliveryDate,
    string Currency,
    string CurrencyCode,
    string? Incoterms,
    IReadOnlyDictionary<string, int> EvaluationWeights,
    bool SealedBidding,
    bool IsSealed,
    Guid? BuyerUserId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? BuyerName,
    Guid? CostCenterId,
    string? AwardMode,
    Guid? AwardedSupplierId,
    Guid? AwardedQuoteId,
    Guid? PurchaseOrderId,
    DateTime? AwardedAt,
    Guid? AwardedByUserId,
    string? Notes,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? LinesCount,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? InvitedCount,
    int BidsReceivedCount,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqLineDto>? Lines,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqAttachmentDto>? Attachments,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqInvitationDto>? Suppliers,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqInvitationDto>? Invitations,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<object>? Bids,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<object>? Quotes,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RfqSourceLinkDto>? SourceRequisitionLinks,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
