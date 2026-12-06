// <copyright file="Tenant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A customer organization of the platform (table "tenants"): the root of the multi-tenant isolation.
/// </summary>
public sealed partial class Tenant : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tenant"/> class.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="legalName">The registered legal name.</param>
    /// <param name="country">The ISO 3166-1 alpha-2 country, "IT" by default.</param>
    /// <param name="defaultCurrency">The ISO 4217 default currency, "EUR" by default.</param>
    public Tenant(string name, string legalName, string country = "IT", string defaultCurrency = "EUR")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultCurrency);

        Name = name.Trim();
        LegalName = legalName.Trim();
        Country = country.Trim().ToUpperInvariant();
        DefaultCurrency = defaultCurrency.Trim().ToUpperInvariant();
        Status = TenantStatus.Active;
        PlanCode = "enterprise";
    }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string LegalName { get; private set; }

    /// <summary>
    /// Gets the Italian fiscal code, when known.
    /// </summary>
    public string? FiscalCode { get; private set; }

    /// <summary>
    /// Gets the VAT number, when known.
    /// </summary>
    public string? VatNumber { get; private set; }

    /// <summary>
    /// Gets the Swiss UID number, when known.
    /// </summary>
    public string? UidNumber { get; private set; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country.
    /// </summary>
    public string Country { get; private set; }

    /// <summary>
    /// Gets the ISO 4217 default currency.
    /// </summary>
    public string DefaultCurrency { get; private set; }

    /// <summary>
    /// Gets the lifecycle status.
    /// </summary>
    public TenantStatus Status { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the tenant is in maintenance: unsafe HTTP methods answer 503.
    /// </summary>
    public bool IsMaintenance { get; private set; }

    /// <summary>
    /// Gets the commercial plan code.
    /// </summary>
    public string PlanCode { get; private set; }

    /// <summary>
    /// Gets a value indicating whether members can enter the tenant.
    /// </summary>
    public bool IsAccessible => Status == TenantStatus.Active;

    /// <summary>
    /// Renames the tenant.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="legalName">The registered legal name.</param>
    public void Rename(string name, string legalName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(legalName);
        Name = name.Trim();
        LegalName = legalName.Trim();
    }

    /// <summary>
    /// Sets the fiscal identifiers.
    /// </summary>
    /// <param name="fiscalCode">The Italian fiscal code.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="uidNumber">The Swiss UID number.</param>
    public void SetFiscalIdentifiers(string? fiscalCode, string? vatNumber, string? uidNumber)
    {
        FiscalCode = Normalize(fiscalCode);
        VatNumber = Normalize(vatNumber);
        UidNumber = Normalize(uidNumber);
    }

    /// <summary>
    /// Changes the commercial plan.
    /// </summary>
    /// <param name="planCode">The plan code.</param>
    public void ChangePlan(string planCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(planCode);
        PlanCode = planCode.Trim();
    }

    /// <summary>
    /// Suspends the tenant.
    /// </summary>
    public void Suspend() => Status = TenantStatus.Suspended;

    /// <summary>
    /// Archives the tenant.
    /// </summary>
    public void Archive() => Status = TenantStatus.Archived;

    /// <summary>
    /// Reactivates the tenant.
    /// </summary>
    public void Activate() => Status = TenantStatus.Active;

    /// <summary>
    /// Turns the maintenance mode on or off.
    /// </summary>
    /// <param name="enabled">Whether the maintenance mode is on.</param>
    public void SetMaintenance(bool enabled) => IsMaintenance = enabled;

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
