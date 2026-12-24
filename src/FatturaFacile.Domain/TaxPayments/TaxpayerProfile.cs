// <copyright file="TaxpayerProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The fiscal identity of the company ("tpc_taxpayer_profiles").</summary>
public sealed class TaxpayerProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the country, IT or CH.</summary>
    public string Country { get; set; } = "IT";

    /// <summary>Gets or sets the fiscal code.</summary>
    public string? FiscalCode { get; set; }

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the name of the taxpayer.</summary>
    public string? TaxpayerName { get; set; }

    /// <summary>Gets or sets the Swiss canton.</summary>
    public string? CantonCode { get; set; }

    /// <summary>Gets or sets the Swiss VAT method, see <see cref="TaxpayerSwissVatMethods"/>.</summary>
    public string SwissVatMethod { get; set; } = TaxpayerSwissVatMethods.NotApplicable;

    /// <summary>Gets or sets the Swiss business identification number.</summary>
    public string? SwissUid { get; set; }

    /// <summary>Gets or sets the overdue tax roll debt, which blocks offsets above the legal threshold.</summary>
    public decimal OverdueTaxRollsAmount { get; set; }

    /// <summary>Gets or sets the IBAN debited by payment orders.</summary>
    public string? DebtorIban { get; set; }

    /// <summary>Gets or sets the INPS registration number.</summary>
    public string? InpsMatricola { get; set; }

    /// <summary>Gets or sets the INPS office code.</summary>
    public string? InpsOfficeCode { get; set; }

    /// <summary>Gets or sets the INAIL office code.</summary>
    public string? InailOfficeCode { get; set; }

    /// <summary>Gets or sets the INAIL insurance position.</summary>
    public string? InailPosition { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
