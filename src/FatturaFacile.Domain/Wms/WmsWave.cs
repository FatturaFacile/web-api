// <copyright file="WmsWave.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A wave of WMS pick tasks released to the floor together, table "wms_waves" (Laravel "WmsWave"). It is planned from a wave rule,
/// released, then completed once every task is closed, or cancelled before any work started.
/// </summary>
public sealed class WmsWave : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest wave number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="WmsWave"/> class, planned.
    /// </summary>
    /// <param name="warehouseId">The warehouse of the wave.</param>
    /// <param name="waveRuleId">The wave rule that planned it.</param>
    /// <param name="number">The wave number.</param>
    /// <param name="taskCount">The tasks the wave holds.</param>
    public WmsWave(Guid warehouseId, Guid? waveRuleId, string number, int taskCount)
    {
        WarehouseId = warehouseId;
        WaveRuleId = waveRuleId;
        Number = CatalogText.Required(number, NumberMaxLength, nameof(number));
        TaskCount = taskCount >= 0 ? taskCount : throw new ArgumentOutOfRangeException(nameof(taskCount), taskCount, "A wave cannot hold a negative number of tasks.");
        Status = WmsWaveStatuses.Planned;
    }

    /// <summary>Initializes a new instance of the <see cref="WmsWave"/> class for the persistence layer.</summary>
    private WmsWave()
    {
        Number = string.Empty;
        Status = WmsWaveStatuses.Planned;
    }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse of the wave.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the wave rule that planned the wave.</summary>
    public Guid? WaveRuleId { get; private set; }

    /// <summary>Gets the wave number.</summary>
    public string Number { get; }

    /// <summary>Gets the status, see <see cref="WmsWaveStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the number of tasks the wave held when it was planned.</summary>
    public int TaskCount { get; }

    /// <summary>Gets when the wave was released.</summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <summary>Gets when the wave was completed.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Releases a planned wave to the floor.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The wave is not planned.</exception>
    public void Release(DateTime at)
    {
        Require(WmsWaveStatuses.Planned);
        Status = WmsWaveStatuses.Released;
        ReleasedAt = at;
    }

    /// <summary>Completes a released wave.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The wave is not released.</exception>
    public void Complete(DateTime at)
    {
        Require(WmsWaveStatuses.Released);
        Status = WmsWaveStatuses.Completed;
        CompletedAt = at;
    }

    /// <summary>Cancels a planned or released wave.</summary>
    /// <exception cref="InvalidOperationException">The wave is completed or already cancelled.</exception>
    public void Cancel()
    {
        if (!WmsWaveStatuses.Open.Contains(Status, StringComparer.Ordinal))
        {
            throw new InvalidOperationException($"The wave is {Status}, it cannot be cancelled.");
        }

        Status = WmsWaveStatuses.Cancelled;
    }

    private void Require(string status)
    {
        if (!string.Equals(Status, status, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"The wave is {Status}, not {status}.");
        }
    }
}
