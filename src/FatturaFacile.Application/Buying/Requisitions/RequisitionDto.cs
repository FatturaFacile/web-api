// <copyright file="RequisitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A purchase requisition as the API shows it (the "requester_user_id" and "requested_delivery_date" fields of Laravel plus
/// the legacy "requestor_user_id" and "required_by_date" aliases).
/// </summary>
/// <param name="Id">The requisition identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="RequisitionNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="RequesterUserId">The requester.</param>
/// <param name="DepartmentId">The department.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="Urgency">The urgency.</param>
/// <param name="RequestedDeliveryDate">The requested delivery date.</param>
/// <param name="EconomicJustification">The economic justification.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalEstimatedAmount">The estimated total.</param>
/// <param name="Status">The status.</param>
/// <param name="BudgetCheckSnapshot">The JSON snapshot of the last budget check.</param>
/// <param name="BudgetWarningAcknowledged">Whether a budget warning was acknowledged.</param>
/// <param name="CurrentApprovalLevel">The tier waiting for a decision.</param>
/// <param name="IsLocked">Whether the approval locks the requisition.</param>
/// <param name="Notes">The notes.</param>
/// <param name="SubmittedAt">The submission instant.</param>
/// <param name="ApprovedAt">The approval instant.</param>
/// <param name="RejectedAt">The rejection instant.</param>
/// <param name="RejectionReason">The rejection reason.</param>
/// <param name="CancelledAt">The cancellation instant.</param>
/// <param name="ConvertedAt">The conversion instant.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
public sealed record RequisitionDto(
    Guid Id,
    Guid? TenantId,
    string RequisitionNumber,
    string Title,
    Guid RequesterUserId,
    Guid? DepartmentId,
    Guid? CostCenterId,
    Guid? ProjectId,
    string Urgency,
    DateOnly? RequestedDeliveryDate,
    string? EconomicJustification,
    string Currency,
    decimal TotalEstimatedAmount,
    string Status,
    string? BudgetCheckSnapshot,
    bool BudgetWarningAcknowledged,
    int? CurrentApprovalLevel,
    bool IsLocked,
    string? Notes,
    DateTime? SubmittedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    string? RejectionReason,
    DateTime? CancelledAt,
    DateTime? ConvertedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Gets the legacy alias of the requester.
    /// </summary>
    [JsonPropertyName("requestor_user_id")]
    public Guid RequestorUserId => RequesterUserId;

    /// <summary>
    /// Gets the legacy alias of the requested delivery date.
    /// </summary>
    [JsonPropertyName("required_by_date")]
    public DateOnly? RequiredByDate => RequestedDeliveryDate;

    /// <summary>
    /// Gets the name of the requester.
    /// </summary>
    public string? RequesterName { get; init; }

    /// <summary>
    /// Gets the code of the cost center.
    /// </summary>
    public string? CostCenterCode { get; init; }

    /// <summary>
    /// Gets the name of the cost center.
    /// </summary>
    public string? CostCenterName { get; init; }

    /// <summary>
    /// Gets the code of the project.
    /// </summary>
    public string? ProjectCode { get; init; }

    /// <summary>
    /// Gets the name of the project.
    /// </summary>
    public string? ProjectName { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public IReadOnlyList<RequisitionLineDto>? Lines { get; init; }

    /// <summary>
    /// Gets the approval history.
    /// </summary>
    public IReadOnlyList<RequisitionApprovalLogDto>? ApprovalLogs { get; init; }

    /// <summary>
    /// Gets the documents created from the requisition.
    /// </summary>
    public IReadOnlyList<RequisitionDocumentLinkDto>? DocumentLinks { get; init; }

    /// <summary>
    /// Gets the approval chain with the state of each tier (detail only).
    /// </summary>
    public IReadOnlyList<RequisitionApprovalStepDto>? ApprovalSteps { get; init; }
}
