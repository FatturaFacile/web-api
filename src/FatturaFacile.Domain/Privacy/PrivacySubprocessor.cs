// <copyright file="PrivacySubprocessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A third party that processes personal data on behalf of the company (table "privacy_subprocessors"), with the outcome of
/// the Swiss nLPD adequacy check of its country.
/// </summary>
/// <param name="name">The name.</param>
/// <param name="serviceType">The kind of service.</param>
/// <param name="countryCode">The ISO country code (two letters).</param>
public sealed class PrivacySubprocessor(string name, string serviceType, string countryCode) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of the service type.
    /// </summary>
    public const int ServiceTypeMaxLength = 120;

    /// <summary>
    /// The maximum length of the safeguard mechanism.
    /// </summary>
    public const int SafeguardMaxLength = 80;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the kind of service.
    /// </summary>
    public string ServiceType { get; } = CatalogText.Required(serviceType, ServiceTypeMaxLength, nameof(serviceType));

    /// <summary>
    /// Gets the upper case ISO country code.
    /// </summary>
    public string CountryCode { get; } = countryCode.Trim().ToUpperInvariant();

    /// <summary>
    /// Gets a value indicating whether the country is adequate for the Swiss nLPD.
    /// </summary>
    public bool IsAdequateCountryNlpd { get; } = PrivacyAdequateCountries.IsAdequate(countryCode.Trim().ToUpperInvariant());

    /// <summary>
    /// Gets the safeguard mechanism of the transfer.
    /// </summary>
    public string? SafeguardMechanism { get; private set; }

    /// <summary>
    /// Gets the date the data processing agreement was signed.
    /// </summary>
    public DateOnly? DpaSignedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the subprocessor is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the safeguard (adequacy decision or standard clauses when none is given), the agreement date and the state.
    /// </summary>
    /// <param name="safeguardMechanism">The safeguard, or <see langword="null"/> for the default of the country.</param>
    /// <param name="dpaSignedAt">The date of the agreement.</param>
    /// <param name="isActive">Whether it is in use.</param>
    public void Describe(string? safeguardMechanism, DateOnly? dpaSignedAt, bool isActive)
    {
        SafeguardMechanism = CatalogText.Optional(safeguardMechanism, SafeguardMaxLength, nameof(safeguardMechanism))
            ?? (IsAdequateCountryNlpd ? PrivacyAdequateCountries.AdequacyDecision : PrivacyAdequateCountries.StandardContractualClauses);
        DpaSignedAt = dpaSignedAt;
        IsActive = isActive;
    }
}
