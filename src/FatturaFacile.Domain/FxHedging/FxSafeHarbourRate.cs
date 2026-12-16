// <copyright file="FxSafeHarbourRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// The annual ESTV / AFC safe harbour interest rate of the circular on advances and loans to and from related parties, the Laravel table
/// "fxh_estv_safe_harbour_rates". Rows without a tenant are the read-only baseline.
/// </summary>
public sealed class FxSafeHarbourRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for the baseline.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the direction, one of <see cref="FxSafeHarbourDirections"/>.</summary>
    public string Direction { get; set; } = FxSafeHarbourDirections.AdvanceToRelated;

    /// <summary>Gets or sets the category, one of <see cref="FxFinancingCategories"/>.</summary>
    public string Category { get; set; } = FxFinancingCategories.Operational;

    /// <summary>Gets or sets the minimum rate an advance to a related party must carry.</summary>
    public decimal? MinLendingRate { get; set; }

    /// <summary>Gets or sets the maximum rate of a loan from a related party that stays deductible.</summary>
    public decimal? MaxBorrowingRate { get; set; }

    /// <summary>Gets or sets the circular the rate comes from.</summary>
    public string? CircularReference { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
