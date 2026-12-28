// <copyright file="PosSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>A cashier shift on a till (table "pos_sessions").</summary>
public sealed class PosSession : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the till.</summary>
    public Guid PosTerminalId { get; set; }

    /// <summary>Gets or sets the cashier.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets when the shift started.</summary>
    public DateTime OpenedAt { get; set; }

    /// <summary>Gets or sets when the shift was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets the cash in the drawer at opening.</summary>
    public decimal OpeningFloat { get; set; }

    /// <summary>Gets or sets the counted cash at closing.</summary>
    public decimal? ClosingCash { get; set; }

    /// <summary>Gets or sets the cash the drawer should hold at closing.</summary>
    public decimal? ExpectedCash { get; set; }

    /// <summary>Gets or sets the counted minus the expected cash.</summary>
    public decimal? CashDifference { get; set; }

    /// <summary>Gets or sets the gross sales of the shift.</summary>
    public decimal TotalSales { get; set; }

    /// <summary>Gets or sets the life cycle status.</summary>
    public string Status { get; set; } = PosSessionStatuses.Open;

    /// <summary>Gets or sets the closing notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets when the blind count started.</summary>
    public DateTime? ClosingStartedAt { get; set; }

    /// <summary>Gets or sets the general ledger entry of the closure.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the client key of the opening request.</summary>
    public Guid? ClientOfflineUuid { get; set; }

    /// <summary>Gets or sets when the drawer last moved; changing it raises the version so two movements cannot both be saved.</summary>
    public DateTime? LastMovementAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
