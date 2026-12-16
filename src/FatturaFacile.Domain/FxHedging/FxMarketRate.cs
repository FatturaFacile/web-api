// <copyright file="FxMarketRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// An FX spot or forward point quoted as "1 base = rate quote", the Laravel table "fxh_market_rates". Rows without a tenant are the
/// read-only baseline of the application; a company stores rows of its own, and a manual row wins over a feed row of the same day.
/// </summary>
public sealed class FxMarketRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for the baseline.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the day the rate is quoted for.</summary>
    public DateOnly RateDate { get; set; }

    /// <summary>Gets or sets the base currency.</summary>
    public string BaseCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the quote currency.</summary>
    public string QuoteCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the tenor in days; zero is the spot.</summary>
    public int TenorDays { get; set; }

    /// <summary>Gets or sets the rate.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the swap points over the spot.</summary>
    public decimal SwapPoints { get; set; }

    /// <summary>Gets or sets the source, one of <see cref="FxRateSources"/>.</summary>
    public string Source { get; set; } = FxRateSources.Manual;

    /// <summary>Gets or sets a value indicating whether the rate was typed by a user.</summary>
    public bool IsManual { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
