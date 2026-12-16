// <copyright file="PickingTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// One routed pick task of a picking wave, table "picking_tasks" (Laravel "PickingTask").
/// </summary>
public sealed class PickingTask : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PickingTask"/> class.
    /// </summary>
    /// <param name="pickingWaveId">The wave.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="handoffSequence">The position of the task in the hand-off chain, from 1.</param>
    public PickingTask(Guid pickingWaveId, Guid warehouseId, int handoffSequence)
    {
        PickingWaveId = pickingWaveId;
        WarehouseId = warehouseId;
        HandoffSequence = handoffSequence;
    }

    private PickingTask()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the wave.</summary>
    public Guid PickingWaveId { get; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the zone of a zone wave task.</summary>
    public Guid? ZoneId { get; private set; }

    /// <summary>Gets the position in the hand-off chain.</summary>
    public int HandoffSequence { get; }

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = WmsPickingItemStatuses.Pending;

    /// <summary>Gets the number of lines.</summary>
    public int TotalLines { get; private set; }

    /// <summary>Gets the routed walk, in meters.</summary>
    public decimal EstimatedWalkDistanceMeters { get; private set; }

    /// <summary>Gets when the task started.</summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>Gets when the task was done.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records the route of the task.</summary>
    /// <param name="zoneId">The zone.</param>
    /// <param name="totalLines">The number of lines.</param>
    /// <param name="distance">The routed walk.</param>
    public void Routed(Guid? zoneId, int totalLines, decimal distance)
    {
        ZoneId = zoneId;
        TotalLines = totalLines;
        EstimatedWalkDistanceMeters = distance;
    }

    /// <summary>Assigns the operator.</summary>
    /// <param name="userId">The operator.</param>
    public void AssignOperator(Guid? userId) => AssignedUserId = userId;

    /// <summary>Cancels the task.</summary>
    public void Cancel() => Status = WmsPickingItemStatuses.Cancelled;

    /// <summary>Puts a pending task in progress.</summary>
    /// <param name="at">The moment.</param>
    public void Start(DateTime at)
    {
        Status = WmsPickingItemStatuses.InProgress;
        StartedAt ??= at;
    }

    /// <summary>Closes the task: every stop is picked, short or cancelled.</summary>
    /// <param name="at">The moment.</param>
    public void Complete(DateTime at)
    {
        Status = WmsPickingItemStatuses.Completed;
        CompletedAt = at;
    }
}
