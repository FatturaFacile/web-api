// <copyright file="CurrencyTranslationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>The translated balances of an entity produced by the last run.</summary>
public sealed class CurrencyTranslationRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the entity.</summary>
    public Guid NodeId { get; set; }

    /// <summary>Gets or sets the functional currency.</summary>
    public string LocalCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the presentation currency.</summary>
    public string PresentationCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the closing rate.</summary>
    public decimal ClosingRate { get; set; }

    /// <summary>Gets or sets the average rate.</summary>
    public decimal AverageRate { get; set; }

    /// <summary>Gets or sets the historical rate.</summary>
    public decimal HistoricalRate { get; set; }

    /// <summary>Gets or sets the opening rate.</summary>
    public decimal? OpeningRate { get; set; }

    /// <summary>Gets or sets the translated assets.</summary>
    public decimal AssetsTranslated { get; set; }

    /// <summary>Gets or sets the translated liabilities.</summary>
    public decimal LiabilitiesTranslated { get; set; }

    /// <summary>Gets or sets the translated equity.</summary>
    public decimal EquityTranslated { get; set; }

    /// <summary>Gets or sets the translated result.</summary>
    public decimal NetIncomeTranslated { get; set; }

    /// <summary>Gets or sets the net assets at the closing rate.</summary>
    public decimal NetAssetsClosing { get; set; }

    /// <summary>Gets or sets the translation difference.</summary>
    public decimal Cta { get; set; }

    /// <summary>Gets or sets the translated lines as JSON.</summary>
    public string LinesJson { get; set; } = string.Empty;

    /// <summary>Gets or sets the translated opening lines as JSON.</summary>
    public string OpeningLinesJson { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
