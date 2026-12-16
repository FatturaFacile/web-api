// <copyright file="WorkOrderDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The values of a new work order (Laravel "CreateMaintenanceWorkOrderDTO").</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="MaintenanceType">The maintenance type.</param>
/// <param name="Priority">The priority.</param>
/// <param name="ScheduledDate">The planned date; today when not given.</param>
/// <param name="PlanId">The plan, if any.</param>
/// <param name="TechnicianId">The technician, if any.</param>
/// <param name="ProblemDescription">The problem, if any.</param>
/// <param name="EstimatedCost">The estimated cost.</param>
public sealed record WorkOrderDraft(
    Guid AssetId,
    string MaintenanceType,
    string Priority,
    DateOnly? ScheduledDate,
    Guid? PlanId,
    Guid? TechnicianId,
    string? ProblemDescription,
    decimal EstimatedCost);
