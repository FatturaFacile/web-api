// <copyright file="TaxEngineRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A rule of the tax determination decision matrix ("tax_engine_determination_rules").</summary>
public sealed class TaxEngineRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the stable key of the rule.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the evaluation order; the lowest is evaluated first.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the country scope of the seller.</summary>
    public string SellerCountry { get; set; } = "*";

    /// <summary>Gets or sets the country scope of the departure.</summary>
    public string ShipFromCountry { get; set; } = "*";

    /// <summary>Gets or sets the country scope of the destination.</summary>
    public string ShipToCountry { get; set; } = "*";

    /// <summary>Gets or sets the buyer type; <see langword="null"/> matches any.</summary>
    public string? BuyerType { get; set; }

    /// <summary>Gets or sets the product tax group; <see langword="null"/> matches any.</summary>
    public string? ProductGroup { get; set; }

    /// <summary>Gets or sets the required state of the OSS threshold.</summary>
    public bool? RequiresOssExceeded { get; set; }

    /// <summary>Gets or sets the required state of the Swiss mail-order threshold.</summary>
    public bool? RequiresMailOrderExceeded { get; set; }

    /// <summary>Gets or sets the required VIES validity.</summary>
    public bool? RequiresValidVies { get; set; }

    /// <summary>Gets or sets the highest consignment value in euro.</summary>
    public decimal? MaxConsignmentValueEur { get; set; }

    /// <summary>Gets or sets the VAT code the rule puts on the document.</summary>
    public string? VatCode { get; set; }

    /// <summary>Gets or sets how the rate is found, see <see cref="TaxRateResolutions"/>.</summary>
    public string RateResolution { get; set; } = TaxRateResolutions.Fixed;

    /// <summary>Gets or sets the regime, see <see cref="TaxRegimes"/>.</summary>
    public string? Regime { get; set; }

    /// <summary>Gets or sets the handling flags, as a JSON array.</summary>
    public string Flags { get; set; } = "[]";

    /// <summary>Gets or sets the names by language, as a JSON object.</summary>
    public string Names { get; set; } = "{}";

    /// <summary>Gets or sets the explanation templates by language, as a JSON object.</summary>
    public string Explanations { get; set; } = "{}";

    /// <summary>Gets or sets a value indicating whether the rule is evaluated.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
