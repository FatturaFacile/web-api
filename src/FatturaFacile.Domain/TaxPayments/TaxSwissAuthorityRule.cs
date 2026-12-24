// <copyright file="TaxSwissAuthorityRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The statutory rule of the installments of a Swiss tax authority ("tpc_swiss_authority_rules").</summary>
public sealed class TaxSwissAuthorityRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the authority level, see <see cref="TaxSwissAuthorityLevels"/>.</summary>
    public string AuthorityLevel { get; set; } = string.Empty;

    /// <summary>Gets or sets the canton; <see langword="null"/> for a federal rule.</summary>
    public string? CantonCode { get; set; }

    /// <summary>Gets or sets the VAT method the rule applies to.</summary>
    public string? VatMethod { get; set; }

    /// <summary>Gets or sets the first tax year.</summary>
    public int TaxYearFrom { get; set; }

    /// <summary>Gets or sets the last tax year.</summary>
    public int? TaxYearTo { get; set; }

    /// <summary>Gets or sets the due dates, comma separated as "yearOffset:MM-dd".</summary>
    public string DueDates { get; set; } = string.Empty;

    /// <summary>Gets or sets the remunerative interest percentage.</summary>
    public decimal RemunerativeRate { get; set; }

    /// <summary>Gets or sets the default interest percentage.</summary>
    public decimal DefaultRate { get; set; }

    /// <summary>Gets or sets the days of grace before default interest accrues.</summary>
    public int GraceDays { get; set; }

    /// <summary>Gets or sets the days of the interest year, 360 or 365.</summary>
    public int DayBasis { get; set; } = 365;

    /// <summary>Gets or sets the profit tax percentage.</summary>
    public decimal ProfitTaxRate { get; set; }

    /// <summary>Gets or sets the capital tax per mille.</summary>
    public decimal CapitalTaxPermille { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
