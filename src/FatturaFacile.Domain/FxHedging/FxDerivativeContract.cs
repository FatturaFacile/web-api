// <copyright file="FxDerivativeContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>An FX derivative contract (forward outright, swap or option collar), the Laravel table "fxh_derivative_contracts".</summary>
public sealed class FxDerivativeContract : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning company, or <see langword="null"/> when the contract is shared.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the contract code, unique per tenant.</summary>
    public string ContractCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the bank counterparty.</summary>
    public Guid? BankCounterpartyId { get; set; }

    /// <summary>Gets or sets the name of the bank counterparty.</summary>
    public string? BankCounterpartyName { get; set; }

    /// <summary>Gets or sets the instrument, one of <see cref="FxInstrumentTypes"/>.</summary>
    public string InstrumentType { get; set; } = FxInstrumentTypes.ForwardOutright;

    /// <summary>Gets or sets the accounting designation, one of <see cref="FxHedgePurposes"/>.</summary>
    public string HedgePurpose { get; set; } = FxHedgePurposes.CashFlowHedge;

    /// <summary>Gets or sets the currency bought.</summary>
    public string BuyCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency sold.</summary>
    public string SellCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the notional in the buy currency.</summary>
    public decimal NotionalAmount { get; set; }

    /// <summary>Gets or sets the contract (strike) rate.</summary>
    public decimal ForwardStrikeRate { get; set; }

    /// <summary>Gets or sets the spot rate at inception.</summary>
    public decimal? SpotRateAtInception { get; set; }

    /// <summary>Gets or sets the swap points.</summary>
    public decimal SwapPoints { get; set; }

    /// <summary>Gets or sets the cap of a collar.</summary>
    public decimal? OptionCapRate { get; set; }

    /// <summary>Gets or sets the floor of a collar.</summary>
    public decimal? OptionFloorRate { get; set; }

    /// <summary>Gets or sets the trade date.</summary>
    public DateOnly TradeDate { get; set; }

    /// <summary>Gets or sets the value date.</summary>
    public DateOnly ValueDate { get; set; }

    /// <summary>Gets or sets the maturity date.</summary>
    public DateOnly MaturityDate { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="FxContractStatuses"/>.</summary>
    public string Status { get; set; } = FxContractStatuses.Draft;

    /// <summary>Gets or sets the jurisdiction whose accounting standard applies.</summary>
    public string Jurisdiction { get; set; } = FxHedgingDefaults.Italy;

    /// <summary>Gets or sets the reporting currency of the company when the contract was created.</summary>
    public string ReportingCurrency { get; set; } = FxHedgingDefaults.DefaultReportingCurrency;

    /// <summary>Gets or sets the description of the hedged item.</summary>
    public string? HedgedItemDescription { get; set; }

    /// <summary>Gets or sets the hedge documentation.</summary>
    public string? HedgeDocumentation { get; set; }

    /// <summary>Gets or sets the notional allocated to commercial items.</summary>
    public decimal AllocatedNotional { get; set; }

    /// <summary>Gets or sets the notional settled so far.</summary>
    public decimal SettledNotional { get; set; }

    /// <summary>Gets or sets the cumulative fair value in the reporting currency.</summary>
    public decimal MarkToMarketFairValue { get; set; }

    /// <summary>Gets or sets the carrying amount in the reporting currency.</summary>
    public decimal CarryingAmount { get; set; }

    /// <summary>Gets or sets the day of the last valuation.</summary>
    public DateOnly? LastMtmValuationDate { get; set; }

    /// <summary>Gets or sets the effective portion of the valuation.</summary>
    public decimal EffectivePortionMtm { get; set; }

    /// <summary>Gets or sets the ineffective portion of the valuation.</summary>
    public decimal IneffectivePortionMtm { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
