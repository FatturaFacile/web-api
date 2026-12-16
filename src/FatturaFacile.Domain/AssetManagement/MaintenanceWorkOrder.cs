// <copyright file="MaintenanceWorkOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A maintenance work order of an asset with its costs and downtime.</summary>
public sealed class MaintenanceWorkOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the plan the order comes from, if any.</summary>
    public Guid? PlanId { get; set; }

    /// <summary>Gets or sets the number, unique in the tenant.</summary>
    public string WorkOrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the maintenance type.</summary>
    public string MaintenanceType { get; set; } = "preventive";

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = "medium";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = MaintenanceStatuses.Scheduled;

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = "not_required";

    /// <summary>Gets or sets a value indicating whether an approval locks the order.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the planned date.</summary>
    public DateOnly ScheduledDate { get; set; }

    /// <summary>Gets or sets when the work started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the work was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the order was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets when the asset stopped.</summary>
    public DateTime? DowntimeStartedAt { get; set; }

    /// <summary>Gets or sets when the asset restarted.</summary>
    public DateTime? DowntimeEndedAt { get; set; }

    /// <summary>Gets or sets the hours of downtime.</summary>
    public decimal DowntimeHours { get; set; }

    /// <summary>Gets or sets the estimated cost.</summary>
    public decimal EstimatedCost { get; set; }

    /// <summary>Gets or sets the labour cost.</summary>
    public decimal LaborCost { get; set; }

    /// <summary>Gets or sets the cost of the spare parts.</summary>
    public decimal PartsCost { get; set; }

    /// <summary>Gets or sets the cost of external services.</summary>
    public decimal ExternalServiceCost { get; set; }

    /// <summary>Gets or sets the total cost.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets a value indicating whether the cost was capitalized as an improvement.</summary>
    public bool CapitalizeAsUpgrade { get; set; }

    /// <summary>Gets or sets the condition of the asset after the work.</summary>
    public string? ConditionAfterMaintenance { get; set; }

    /// <summary>Gets or sets the meter reading at completion.</summary>
    public decimal? MeterReadingAtCompletion { get; set; }

    /// <summary>Gets or sets the technician.</summary>
    public Guid? AssignedTechnicianId { get; set; }

    /// <summary>Gets or sets the journal entry of a capitalized order.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the problem.</summary>
    public string? ProblemDescription { get; set; }

    /// <summary>Gets or sets the resolution or the reason of cancellation.</summary>
    public string? ResolutionNotes { get; set; }

    /// <summary>Gets or sets the free list of consumed parts as JSON.</summary>
    public string? PartsConsumedJson { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
