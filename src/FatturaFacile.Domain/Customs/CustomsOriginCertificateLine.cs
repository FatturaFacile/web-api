// <copyright file="CustomsOriginCertificateLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A goods line of an origin certificate ("customs_origin_certificate_lines").</summary>
public sealed class CustomsOriginCertificateLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the certificate.</summary>
    public Guid CertificateId { get; set; }

    /// <summary>Gets or sets the position, from 1.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the invoice line.</summary>
    public Guid? InvoiceItemId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the tariff code.</summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the origin criterion, see <see cref="CustomsOriginCriteria"/>.</summary>
    public string OriginCriterion { get; set; } = CustomsOriginCriteria.WhollyObtained;

    /// <summary>Gets or sets the detail of the criterion.</summary>
    public string? OriginCriterionDetail { get; set; }

    /// <summary>Gets or sets the country of origin.</summary>
    public string? CountryOfOrigin { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the gross mass in kilograms.</summary>
    public decimal? GrossWeightKg { get; set; }

    /// <summary>Gets or sets the value in the currency of the invoice.</summary>
    public decimal Value { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
