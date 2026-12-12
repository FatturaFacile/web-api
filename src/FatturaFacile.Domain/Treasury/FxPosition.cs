// <copyright file="FxPosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The exposure to one foreign currency at a day, table "fx_positions" (Laravel "FxPosition").
/// </summary>
public sealed class FxPosition : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FxPosition"/> class.
    /// </summary>
    /// <param name="currency">The foreign currency.</param>
    /// <param name="asOfDate">The day.</param>
    /// <param name="baseCurrency">The accounting currency.</param>
    public FxPosition(string currency, DateOnly asOfDate, string baseCurrency)
    {
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        AsOfDate = asOfDate;
        BaseCurrency = CatalogText.Required(baseCurrency, 3, nameof(baseCurrency)).ToUpperInvariant();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FxPosition"/> class for the persistence layer.
    /// </summary>
    private FxPosition()
    {
        Currency = BaseCurrency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the foreign currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the day.</summary>
    public DateOnly AsOfDate { get; }

    /// <summary>Gets the accounting currency.</summary>
    public string BaseCurrency { get; }

    /// <summary>Gets the company the position was asked for, if any.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the balance of the bank accounts.</summary>
    public decimal TotalCashHoldings { get; private set; }

    /// <summary>Gets the open receivables.</summary>
    public decimal OpenArExposure { get; private set; }

    /// <summary>Gets the pending payments.</summary>
    public decimal OpenApExposure { get; private set; }

    /// <summary>Gets cash plus receivables less payments.</summary>
    public decimal NetExposure { get; private set; }

    /// <summary>Gets the latest published rate, units of the currency per unit of the accounting currency.</summary>
    public decimal LatestSpotRate { get; private set; }

    /// <summary>Gets the one day value at risk at 95%, or <see langword="null"/> when the rate history is too short.</summary>
    public decimal? Var95Daily { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the amounts of the day.</summary>
    /// <param name="companyId">The company, if any.</param>
    /// <param name="cash">The bank balances.</param>
    /// <param name="receivables">The open receivables.</param>
    /// <param name="payments">The pending payments.</param>
    /// <param name="spotRate">The latest rate.</param>
    /// <param name="var95">The value at risk, if known.</param>
    public void Measure(Guid? companyId, decimal cash, decimal receivables, decimal payments, decimal spotRate, decimal? var95)
    {
        CompanyId = companyId;
        TotalCashHoldings = cash;
        OpenArExposure = receivables;
        OpenApExposure = payments;
        NetExposure = cash + receivables - payments;
        LatestSpotRate = spotRate;
        Var95Daily = var95;
    }
}
