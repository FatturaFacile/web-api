// <copyright file="PortfolioStampRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The stamp duty rule of a country and instrument, table "portfolio_stamp_rules" (Laravel "StampRule"). A rule without a tenant is a
/// read-only global default; a company rule of the same country and instrument overrides it.
/// </summary>
/// <param name="country">The ISO 3166 country.</param>
/// <param name="effectType">The kind of bill.</param>
public sealed class PortfolioStampRule(string country, string effectType) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the country.</summary>
    public string Country { get; private set; } = country;

    /// <summary>Gets the kind of bill.</summary>
    public string EffectType { get; private set; } = effectType;

    /// <summary>Gets the rate per mille.</summary>
    public decimal RatePerMille { get; private set; }

    /// <summary>Gets the block the duty is charged on.</summary>
    public decimal RoundingUnit { get; private set; } = 100m;

    /// <summary>Gets the smallest duty.</summary>
    public decimal MinAmount { get; private set; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; private set; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Tells whether the rule applies on a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when active and valid.</returns>
    public bool IsValidOn(DateOnly date) => IsActive && !(ValidFrom > date) && !(ValidTo < date);

    /// <summary>Sets the country and instrument.</summary>
    /// <param name="country">The country.</param>
    /// <param name="effectType">The kind of bill.</param>
    public void Retarget(string country, string effectType)
    {
        Country = country;
        EffectType = effectType;
    }

    /// <summary>Sets the figures of the duty.</summary>
    /// <param name="ratePerMille">The rate per mille.</param>
    /// <param name="roundingUnit">The block.</param>
    /// <param name="minAmount">The smallest duty.</param>
    public void SetDuty(decimal ratePerMille, decimal roundingUnit, decimal minAmount)
    {
        RatePerMille = ratePerMille;
        RoundingUnit = roundingUnit;
        MinAmount = minAmount;
    }

    /// <summary>Sets the validity and the legal reference.</summary>
    /// <param name="validFrom">The first day.</param>
    /// <param name="validTo">The last day.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <param name="legalReference">The legal reference.</param>
    public void SetValidity(DateOnly? validFrom, DateOnly? validTo, bool isActive, string? legalReference)
    {
        ValidFrom = validFrom;
        ValidTo = validTo;
        IsActive = isActive;
        LegalReference = legalReference;
    }
}
