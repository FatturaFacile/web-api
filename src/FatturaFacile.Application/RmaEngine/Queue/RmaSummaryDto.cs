// <copyright file="RmaSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// The KPI strip of the workbench (Laravel "GetRmaInspectionQueueQuery::summary").
/// </summary>
/// <param name="PendingApproval">The returns that wait for a decision.</param>
/// <param name="InTransit">The approved returns on their way.</param>
/// <param name="AwaitingInspection">The returns received and not inspected yet.</param>
/// <param name="ReadyForSettlement">The inspected returns that wait for the refund.</param>
/// <param name="SettledThisMonth">The returns settled since the start of the month.</param>
/// <param name="RefundedThisMonth">The total refunded since the start of the month.</param>
public sealed record RmaSummaryDto(
    RmaStageDto PendingApproval,
    RmaStageDto InTransit,
    RmaStageDto AwaitingInspection,
    RmaStageDto ReadyForSettlement,
    int SettledThisMonth,
    decimal RefundedThisMonth);
