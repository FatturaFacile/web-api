// <copyright file="PickingWave.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A picking wave: sales orders picked together with one strategy, table "picking_waves" (Laravel "PickingWave").
/// </summary>
public sealed class PickingWave : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest wave number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="PickingWave"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="waveNumber">The document number.</param>
    /// <param name="strategy">The picking strategy.</param>
    /// <param name="stagingBinId">The bin the picked goods go to.</param>
    public PickingWave(Guid warehouseId, string waveNumber, string strategy, Guid stagingBinId)
    {
        WarehouseId = warehouseId;
        WaveNumber = waveNumber;
        Strategy = strategy;
        StagingBinId = stagingBinId;
    }

    private PickingWave()
    {
        WaveNumber = string.Empty;
        Strategy = WmsPickingStrategies.Wave;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the document number.</summary>
    public string WaveNumber { get; }

    /// <summary>Gets the wave rule the wave was planned with.</summary>
    public Guid? RuleId { get; private set; }

    /// <summary>Gets the picking strategy.</summary>
    public string Strategy { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = WmsPickingWaveStatuses.Draft;

    /// <summary>Gets the cart of a cluster wave.</summary>
    public Guid? CartId { get; private set; }

    /// <summary>Gets the bin the picked goods go to.</summary>
    public Guid StagingBinId { get; }

    /// <summary>Gets the order cut-off the wave was planned with.</summary>
    public DateTime? CutoffAt { get; private set; }

    /// <summary>Gets when the picking should start.</summary>
    public DateTime? PlannedStartAt { get; private set; }

    /// <summary>Gets when the wave was released.</summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <summary>Gets when the picking started.</summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>Gets when the wave was finished or cancelled.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets the number of orders.</summary>
    public int TotalOrders { get; private set; }

    /// <summary>Gets the number of pick lines.</summary>
    public int TotalLines { get; private set; }

    /// <summary>Gets the units to pick.</summary>
    public decimal TotalUnits { get; private set; }

    /// <summary>Gets the weight of the orders.</summary>
    public decimal TotalWeightKg { get; private set; }

    /// <summary>Gets the walk of the routed tasks, in meters.</summary>
    public decimal EstimatedWalkDistanceMeters { get; private set; }

    /// <summary>Gets the walk of picking order by order, in meters.</summary>
    public decimal BaselineWalkDistanceMeters { get; private set; }

    /// <summary>Gets the share of the walk saved.</summary>
    public decimal DistanceSavedPercent { get; private set; }

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records what the wave was planned from.</summary>
    /// <param name="ruleId">The wave rule.</param>
    /// <param name="cutoffAt">The order cut-off.</param>
    public void PlannedFrom(Guid? ruleId, DateTime? cutoffAt)
    {
        RuleId = ruleId;
        CutoffAt = cutoffAt;
    }

    /// <summary>Replaces the notes and the planned start.</summary>
    /// <param name="notes">The notes.</param>
    /// <param name="plannedStartAt">The planned start.</param>
    public void Describe(string? notes, DateTime? plannedStartAt)
    {
        Notes = notes;
        PlannedStartAt = plannedStartAt;
    }

    /// <summary>Assigns the operator.</summary>
    /// <param name="userId">The operator, or null to unassign.</param>
    public void AssignOperator(Guid? userId) => AssignedUserId = userId;

    /// <summary>Assigns the cart.</summary>
    /// <param name="cartId">The cart.</param>
    public void UseCart(Guid? cartId) => CartId = cartId;

    /// <summary>Records the size of the wave.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="units">The units.</param>
    /// <param name="weightKg">The weight.</param>
    public void Sized(int orders, decimal units, decimal weightKg)
    {
        TotalOrders = orders;
        TotalUnits = units;
        TotalWeightKg = weightKg;
    }

    /// <summary>Records the routed walk.</summary>
    /// <param name="lines">The pick lines.</param>
    /// <param name="distance">The routed walk.</param>
    /// <param name="baseline">The walk order by order.</param>
    /// <param name="savedPercent">The share saved.</param>
    public void Routed(int lines, decimal distance, decimal baseline, decimal savedPercent)
    {
        TotalLines = lines;
        EstimatedWalkDistanceMeters = distance;
        BaselineWalkDistanceMeters = baseline;
        DistanceSavedPercent = savedPercent;
    }

    /// <summary>Offers the wave to the operators.</summary>
    /// <param name="at">The moment.</param>
    public void Release(DateTime at)
    {
        Status = WmsPickingWaveStatuses.Released;
        ReleasedAt = at;
    }

    /// <summary>Moves the wave along the picking progress.</summary>
    /// <param name="status">The new status.</param>
    /// <param name="at">The moment.</param>
    public void Advance(string status, DateTime at)
    {
        Status = status;
        if (!string.Equals(status, WmsPickingWaveStatuses.Released, StringComparison.Ordinal))
        {
            StartedAt ??= at;
        }
    }

    /// <summary>Completes the wave: every order is packed.</summary>
    /// <param name="at">The moment.</param>
    public void Complete(DateTime at)
    {
        Status = WmsPickingWaveStatuses.Completed;
        StartedAt ??= at;
        CompletedAt = at;
    }

    /// <summary>Cancels the wave.</summary>
    /// <param name="at">The moment.</param>
    public void Cancel(DateTime at)
    {
        Status = WmsPickingWaveStatuses.Cancelled;
        CompletedAt = at;
    }
}
