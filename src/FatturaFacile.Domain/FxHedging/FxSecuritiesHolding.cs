// <copyright file="FxSecuritiesHolding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>A position of the securities and liquidity investment portfolio (dossier titoli), the Laravel table "fxh_securities_holdings".</summary>
public sealed class FxSecuritiesHolding : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning company, or <see langword="null"/> when the position is shared.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the custody bank account.</summary>
    public Guid? CustodyBankAccountId { get; set; }

    /// <summary>Gets or sets the ISIN code.</summary>
    public string IsinCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the security.</summary>
    public string SecurityName { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the issuer.</summary>
    public string? IssuerName { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the asset class, one of <see cref="FxAssetClasses"/>.</summary>
    public string AssetClass { get; set; } = FxAssetClasses.GovernmentBond;

    /// <summary>Gets or sets the quantity (the nominal of a bond).</summary>
    public decimal QuantityNominal { get; set; }

    /// <summary>Gets or sets the weighted average purchase price.</summary>
    public decimal AveragePurchasePrice { get; set; }

    /// <summary>Gets or sets the current market price.</summary>
    public decimal CurrentMarketPrice { get; set; }

    /// <summary>Gets or sets the day of the market price.</summary>
    public DateOnly? PriceDate { get; set; }

    /// <summary>Gets or sets the accrued coupon (rateo).</summary>
    public decimal AccruedCouponRateo { get; set; }

    /// <summary>Gets or sets the coupon rate, in percent.</summary>
    public decimal? CouponRate { get; set; }

    /// <summary>Gets or sets the coupon frequency, one of <see cref="FxCouponFrequencies"/>.</summary>
    public string CouponFrequency { get; set; } = FxCouponFrequencies.None;

    /// <summary>Gets or sets the purchase date.</summary>
    public DateOnly? PurchaseDate { get; set; }

    /// <summary>Gets or sets the maturity date.</summary>
    public DateOnly? MaturityDate { get; set; }

    /// <summary>Gets or sets the unrealised result.</summary>
    public decimal UnrealizedPnl { get; set; }

    /// <summary>Gets or sets the realised result.</summary>
    public decimal RealizedPnl { get; set; }

    /// <summary>Gets or sets the income received.</summary>
    public decimal IncomeReceived { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="FxHoldingStatuses"/>.</summary>
    public string Status { get; set; } = FxHoldingStatuses.Open;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
