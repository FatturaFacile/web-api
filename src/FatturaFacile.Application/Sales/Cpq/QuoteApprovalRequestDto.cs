// <copyright file="QuoteApprovalRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The approval of one level of a quote (Laravel "QuoteApprovalRequestResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="QuoteId">The quote.</param>
/// <param name="Level">The level.</param>
/// <param name="RequiredRole">The role that decides the level.</param>
/// <param name="Status">The status: pending, approved or rejected.</param>
/// <param name="Triggers">The thresholds that triggered the level.</param>
/// <param name="RequestedBy">The user that submitted the quote.</param>
/// <param name="ApprovedBy">The user that approved the level.</param>
/// <param name="RejectedBy">The user that rejected the quote.</param>
/// <param name="DecidedAt">The instant of the decision.</param>
/// <param name="RejectionReason">The reason of the rejection.</param>
public sealed record QuoteApprovalRequestDto(
    Guid Id,
    Guid QuoteId,
    int Level,
    string RequiredRole,
    string Status,
    IReadOnlyList<QuoteApprovalTrigger> Triggers,
    Guid? RequestedBy,
    Guid? ApprovedBy,
    Guid? RejectedBy,
    DateTime? DecidedAt,
    string? RejectionReason)
{
    /// <summary>
    /// Builds the DTO of an approval request.
    /// </summary>
    /// <param name="request">The approval request.</param>
    /// <returns>The DTO.</returns>
    public static QuoteApprovalRequestDto From(QuoteApprovalRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new QuoteApprovalRequestDto(
            request.Id,
            request.QuoteId,
            request.Level,
            request.RequiredRole,
            request.Status,
            QuoteApprovalTriggers.Parse(request.Triggers),
            request.RequestedBy,
            request.ApprovedBy,
            request.RejectedBy,
            request.DecidedAt,
            request.RejectionReason);
    }
}
