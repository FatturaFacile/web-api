// <copyright file="TaxEngineExchangeRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A euro reference rate ("tax_engine_exchange_rates").</summary>
public sealed class TaxEngineExchangeRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the day of publication.</summary>
    public DateOnly RateDate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the units of the currency for one euro.</summary>
    public decimal RatePerEur { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
