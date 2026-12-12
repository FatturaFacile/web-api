// <copyright file="SlottingRecommendation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A proposal to move an item to a bin that suits its velocity, table "wms_slotting_recommendations" (Laravel
/// "WmsSlottingRecommendation"). Accepting it creates a move task.
/// </summary>
public sealed class SlottingRecommendation : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SlottingRecommendation"/> class, pending.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="stockItemId">The stock item to move.</param>
    /// <param name="toBinId">The bin to move it to.</param>
    /// <param name="proposal">The analysis behind the proposal.</param>
    /// <exception cref="ArgumentOutOfRangeException">The class is not A, B or C or the period is not positive.</exception>
    public SlottingRecommendation(Guid warehouseId, Guid stockItemId, Guid toBinId, SlottingProposal proposal)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        WarehouseId = warehouseId;
        StockItemId = stockItemId;
        ToBinId = toBinId;
        AbcClass = WmsAbcClasses.All.Contains(proposal.AbcClass, StringComparer.Ordinal)
            ? proposal.AbcClass
            : throw new ArgumentOutOfRangeException(nameof(proposal), proposal.AbcClass, "The class must be A, B or C.");
        Velocity = proposal.Velocity;
        PeriodDays = proposal.PeriodDays > 0
            ? proposal.PeriodDays
            : throw new ArgumentOutOfRangeException(nameof(proposal), proposal.PeriodDays, "The period must be at least one day.");
        SlottingRuleId = proposal.SlottingRuleId;
        FromBinId = proposal.FromBinId;
        TargetBinType = CatalogText.Required(proposal.TargetBinType, 30, nameof(proposal));
        Reason = CatalogText.Optional(proposal.Reason, ReasonMaxLength, nameof(proposal));
        Status = WmsSlottingStatuses.Pending;
    }

    /// <summary>Initializes a new instance of the <see cref="SlottingRecommendation"/> class for the persistence layer.</summary>
    private SlottingRecommendation()
    {
        AbcClass = WmsAbcClasses.All[0];
        TargetBinType = string.Empty;
        Status = WmsSlottingStatuses.Pending;
    }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the stock item to move.</summary>
    public Guid StockItemId { get; }

    /// <summary>Gets the slotting rule that chose the target.</summary>
    public Guid? SlottingRuleId { get; private set; }

    /// <summary>Gets the velocity class of the item.</summary>
    public string AbcClass { get; }

    /// <summary>Gets the picks per day over the period.</summary>
    public decimal Velocity { get; }

    /// <summary>Gets the days analysed.</summary>
    public int PeriodDays { get; }

    /// <summary>Gets the bin that holds most of the item.</summary>
    public Guid? FromBinId { get; private set; }

    /// <summary>Gets the bin to move the item to.</summary>
    public Guid ToBinId { get; }

    /// <summary>Gets the type of bin the item belongs in.</summary>
    public string TargetBinType { get; }

    /// <summary>Gets the status, see <see cref="WmsSlottingStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the move task an accepted recommendation created.</summary>
    public Guid? TaskId { get; private set; }

    /// <summary>Gets when the recommendation was accepted or rejected.</summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>Gets the explanation of the proposal.</summary>
    public string? Reason { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Accepts a pending recommendation.</summary>
    /// <param name="taskId">The move task created for it.</param>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The recommendation is not pending.</exception>
    public void Accept(Guid taskId, DateTime at)
    {
        RequirePending();
        Status = WmsSlottingStatuses.Accepted;
        TaskId = taskId;
        DecidedAt = at;
    }

    /// <summary>Rejects a pending recommendation.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The recommendation is not pending.</exception>
    public void Reject(DateTime at)
    {
        RequirePending();
        Status = WmsSlottingStatuses.Rejected;
        DecidedAt = at;
    }

    private void RequirePending()
    {
        if (!string.Equals(Status, WmsSlottingStatuses.Pending, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"The recommendation is {Status}, not pending.");
        }
    }
}
