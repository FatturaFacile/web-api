// <copyright file="TaxEngineOssReturnLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A line of a return by Member State of consumption, category and rate ("tax_engine_oss_return_lines").</summary>
public sealed class TaxEngineOssReturnLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the return.</summary>
    public Guid OssReturnId { get; set; }

    /// <summary>Gets or sets the Member State of consumption.</summary>
    public string CountryIso2 { get; set; } = string.Empty;

    /// <summary>Gets or sets the tax category.</summary>
    public string TaxCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT rate in percent.</summary>
    public decimal VatRateApplied { get; set; }

    /// <summary>Gets or sets the taxable base in euro.</summary>
    public decimal TaxableBaseEur { get; set; }

    /// <summary>Gets or sets the VAT in euro.</summary>
    public decimal VatAmountEur { get; set; }

    /// <summary>Gets or sets the number of documents.</summary>
    public int InvoiceCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
