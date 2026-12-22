// <copyright file="GelatoPasteurizationChurnLot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A pasteurization or churning production lot with HACCP curve and yield tracking ("gelato_pasteurization_churn_lots").
/// </summary>
public sealed class GelatoPasteurizationChurnLot : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the lot code.</summary>
    public string LotCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the lot kind, see <see cref="GelatoLotKinds"/>.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the production method, see <see cref="GelatoLotMethods"/>.</summary>
    public string Method { get; set; } = GelatoLotMethods.Direct;

    /// <summary>Gets or sets the optional recipe identifier.</summary>
    public Guid? RecipeId { get; set; }

    /// <summary>Gets or sets the optional parent base lot identifier (two-stage method).</summary>
    public Guid? ParentLotId { get; set; }

    /// <summary>Gets or sets the lot status, see <see cref="GelatoLotStatuses"/>.</summary>
    public string Status { get; set; } = GelatoLotStatuses.InProgress;

    /// <summary>Gets or sets the operator user identifier.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the equipment name/code.</summary>
    public string? Equipment { get; set; }

    /// <summary>Gets or sets the liquid mix weight in grams.</summary>
    public decimal MixWeightGrams { get; set; }

    /// <summary>Gets or sets the liquid mix volume in liters.</summary>
    public decimal MixVolumeLiters { get; set; }

    /// <summary>Gets or sets the finished gelato volume in liters.</summary>
    public decimal? GelatoVolumeLiters { get; set; }

    /// <summary>Gets or sets the calculated overrun percentage.</summary>
    public decimal? OverrunPercent { get; set; }

    /// <summary>Gets or sets the finished yield in grams.</summary>
    public decimal? YieldGrams { get; set; }

    /// <summary>Gets or sets the finished yield in tubs.</summary>
    public int? YieldTubs { get; set; }

    /// <summary>Gets or sets when aging started (for base lots).</summary>
    public DateTime? AgedSince { get; set; }

    /// <summary>Gets or sets the aging duration in minutes.</summary>
    public int? AgingMinutes { get; set; }

    /// <summary>Gets or sets the recorded HACCP thermal readings as JSON.</summary>
    public string? HaccpReadingsJson { get; set; }

    /// <summary>Gets or sets whether the HACCP curve passed.</summary>
    public bool? HaccpPassed { get; set; }

    /// <summary>Gets or sets the HACCP finding codes as JSON.</summary>
    public string? HaccpFindingsJson { get; set; }

    /// <summary>Gets or sets when the lot started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the lot completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
