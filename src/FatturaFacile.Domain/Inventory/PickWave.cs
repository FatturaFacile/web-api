// <copyright file="PickWave.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A picking wave (table "pick_waves", Laravel "PickWave"): several sales orders of one warehouse released together, one pick list per
/// order, staged in the same shipping bin. The wave is completed when every pick list is shipped or cancelled.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="waveNumber">The wave number.</param>
/// <param name="stagingBinId">The staging or shipping bin the picks go to.</param>
public sealed class PickWave(Guid warehouseId, string waveNumber, Guid stagingBinId) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The status of a wave that is being picked.</summary>
    public const string Released = "released";

    /// <summary>The status of a wave whose pick lists are all shipped or cancelled.</summary>
    public const string Completed = "completed";

    /// <summary>The status of a cancelled wave.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Released, Completed, Cancelled];

    /// <summary>Gets the bin types that can stage picked goods waiting for shipment.</summary>
    public static IReadOnlyList<string> StagingBinTypes { get; } = ["staging", "shipping"];

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>Gets the wave number.</summary>
    public string WaveNumber { get; } = waveNumber;

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = Released;

    /// <summary>Gets the staging bin.</summary>
    public Guid StagingBinId { get; } = stagingBinId;

    /// <summary>Gets the picker the lists are assigned to.</summary>
    public Guid? AssignedPickerUserId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the shortages as JSON: the order lines the warehouse could not cover.</summary>
    public string? Shortages { get; private set; }

    /// <summary>Gets when the wave was released (UTC).</summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <summary>Gets when the wave was completed or cancelled (UTC).</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the release of the wave.
    /// </summary>
    /// <param name="pickerUserId">The picker.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="at">When it was released (UTC).</param>
    public void Release(Guid? pickerUserId, string? notes, DateTime at)
    {
        AssignedPickerUserId = pickerUserId;
        Notes = notes;
        ReleasedAt = at;
    }

    /// <summary>
    /// Records what the warehouse could not cover.
    /// </summary>
    /// <param name="shortagesJson">The shortages as JSON, or <see langword="null"/> when there are none.</param>
    public void SetShortages(string? shortagesJson) => Shortages = shortagesJson;

    /// <summary>
    /// Closes the wave.
    /// </summary>
    /// <param name="status">The final status, <see cref="Completed"/> or <see cref="Cancelled"/>.</param>
    /// <param name="at">When (UTC).</param>
    public void Close(string status, DateTime at)
    {
        Status = status;
        CompletedAt = at;
    }
}
