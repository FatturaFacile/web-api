// <copyright file="Company.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A legal entity of a tenant (table "companies"); the active company of a request comes from the "X-Company-Id" header.
/// </summary>
public sealed class Company : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Company"/> class.
    /// </summary>
    /// <param name="code">The company code, unique within the tenant.</param>
    /// <param name="legalName">The registered legal name.</param>
    /// <param name="country">The ISO 3166-1 alpha-2 country, "IT" by default.</param>
    /// <param name="currency">The ISO 4217 currency, "EUR" by default.</param>
    public Company(string code, string legalName, string country = "IT", string currency = "EUR")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        Code = code.Trim().ToUpperInvariant();
        LegalName = legalName.Trim();
        Country = country.Trim().ToUpperInvariant();
        Currency = currency.Trim().ToUpperInvariant();
        IsActive = true;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the parent company of a group structure, when any.
    /// </summary>
    public Guid? ParentCompanyId { get; private set; }

    /// <summary>
    /// Gets the company code, unique within the tenant.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string LegalName { get; private set; }

    /// <summary>
    /// Gets the trade name, when different from the legal name.
    /// </summary>
    public string? TradeName { get; private set; }

    /// <summary>
    /// Gets the VAT number, when known.
    /// </summary>
    public string? VatNumber { get; private set; }

    /// <summary>
    /// Gets the tax code, when known.
    /// </summary>
    public string? TaxCode { get; private set; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country.
    /// </summary>
    public string Country { get; }

    /// <summary>
    /// Gets the ISO 4217 currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets a value indicating whether the company is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Gets the consolidation method, one of <see cref="CompanyConsolidationMethods"/>.
    /// </summary>
    public string ConsolidationMethod { get; private set; } = CompanyConsolidationMethods.Full;

    /// <summary>
    /// Gets the percentage of the company the group owns.
    /// </summary>
    public decimal OwnershipPercentage { get; private set; } = 100m;

    /// <summary>
    /// Gets a value indicating whether customers and products are shared with the group.
    /// </summary>
    public bool SharesMasterData { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets how the company belongs to its group.
    /// </summary>
    /// <param name="consolidationMethod">The consolidation method.</param>
    /// <param name="ownershipPercentage">The owned percentage, from 0 to 100.</param>
    /// <param name="sharesMasterData">Whether the master data is shared with the group.</param>
    /// <exception cref="ArgumentException">The method is unknown.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is out of range.</exception>
    public void SetGroupStructure(string consolidationMethod, decimal ownershipPercentage, bool sharesMasterData)
    {
        if (!CompanyConsolidationMethods.All.Contains(consolidationMethod, StringComparer.Ordinal))
        {
            throw new ArgumentException("Unknown consolidation method.", nameof(consolidationMethod));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(ownershipPercentage);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(ownershipPercentage, 100m);
        ConsolidationMethod = consolidationMethod;
        OwnershipPercentage = ownershipPercentage;
        SharesMasterData = sharesMasterData;
    }

    /// <summary>
    /// Updates the registry data.
    /// </summary>
    /// <param name="legalName">The registered legal name.</param>
    /// <param name="tradeName">The trade name.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="taxCode">The tax code.</param>
    public void UpdateRegistry(string legalName, string? tradeName, string? vatNumber, string? taxCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        LegalName = legalName.Trim();
        TradeName = Normalize(tradeName);
        VatNumber = Normalize(vatNumber);
        TaxCode = Normalize(taxCode);
    }

    /// <summary>
    /// Places the company under a parent company, or detaches it.
    /// </summary>
    /// <param name="parentCompanyId">The parent company, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">The company would be its own parent.</exception>
    public void SetParent(Guid? parentCompanyId)
    {
        if (parentCompanyId == Id)
        {
            throw new ArgumentException("A company cannot be its own parent.", nameof(parentCompanyId));
        }

        ParentCompanyId = parentCompanyId;
    }

    /// <summary>
    /// Activates the company.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Deactivates the company.
    /// </summary>
    public void Deactivate() => IsActive = false;

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
