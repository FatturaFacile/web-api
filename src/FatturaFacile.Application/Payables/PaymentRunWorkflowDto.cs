// <copyright file="PaymentRunWorkflowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Who prepared, submitted, approved, rejected and executed a payment run, and when.
/// </summary>
/// <param name="CreatedBy">Who prepared the run.</param>
/// <param name="SubmittedBy">Who sent the run to the CFO.</param>
/// <param name="SubmittedAt">When the run was sent to the CFO.</param>
/// <param name="ApprovedBy">Who approved the run.</param>
/// <param name="ApprovedAt">When the run was approved.</param>
/// <param name="RejectedBy">Who rejected the run.</param>
/// <param name="RejectedAt">When the run was rejected.</param>
/// <param name="RejectionReason">Why the run was rejected.</param>
/// <param name="ExecutedBy">Who executed the run.</param>
/// <param name="ExecutedAt">When the run was executed.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]

public sealed record PaymentRunWorkflowDto(
    Guid? CreatedBy,
    Guid? SubmittedBy,
    string? SubmittedAt,
    Guid? ApprovedBy,
    string? ApprovedAt,
    Guid? RejectedBy,
    string? RejectedAt,
    string? RejectionReason,
    Guid? ExecutedBy,
    string? ExecutedAt);
