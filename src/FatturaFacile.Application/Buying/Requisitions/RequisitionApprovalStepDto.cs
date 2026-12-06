// <copyright file="RequisitionApprovalStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The state of one tier of the approval chain.
/// </summary>
/// <param name="Level">The tier level.</param>
/// <param name="Label">The label.</param>
/// <param name="ApproverType">The approver type.</param>
/// <param name="ApproverValue">The approver role or user.</param>
/// <param name="Status">"approved", "rejected", "pending" or "upcoming".</param>
/// <param name="DecidedByUserId">The deciding user.</param>
/// <param name="CompletedAt">The decision instant.</param>
/// <param name="Comment">The decision comment.</param>
public sealed record RequisitionApprovalStepDto(int Level, string Label, string ApproverType, string ApproverValue, string Status, Guid? DecidedByUserId, DateTime? CompletedAt, string? Comment);
