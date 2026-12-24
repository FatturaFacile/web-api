// <copyright file="TaxEngineVatRateInterval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A validity interval of the rate of a VAT code ("tax_engine_vat_rate_intervals").</summary>
public sealed class TaxEngineVatRateInterval : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the VAT code.</summary>
    public Guid VatCodeId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day; <see langword="null"/> while the rate is in force.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the rate in percent.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the Swiss AFC / ESTV form cipher.</summary>
    public string? EstvFormCode { get; set; }

    /// <summary>Gets or sets the Italian SDI Natura code.</summary>
    public string? SdiNaturaCode { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
