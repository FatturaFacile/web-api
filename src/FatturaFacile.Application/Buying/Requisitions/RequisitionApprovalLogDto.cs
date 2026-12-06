// <copyright file="RequisitionApprovalLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// An entry of the approval history of a requisition.
/// </summary>
/// <param name="Id">The entry identifier.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="ApprovalStepLevel">The tier.</param>
/// <param name="ApproverUserId">The acting user.</param>
/// <param name="Action">The action.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Comment">The comment.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client user agent.</param>
/// <param name="Metadata">The JSON metadata.</param>
/// <param name="ActedAt">The instant of the action.</param>
public sealed record RequisitionApprovalLogDto(
    Guid Id,
    Guid PurchaseRequisitionId,
    int ApprovalStepLevel,
    Guid? ApproverUserId,
    string Action,
    string Channel,
    string? Comment,
    string? IpAddress,
    string? UserAgent,
    string? Metadata,
    DateTime ActedAt);
