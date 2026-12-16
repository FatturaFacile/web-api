// <copyright file="DebtJurisdictionResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Decides which jurisdiction (Swiss or Italian) a debt falls under (Laravel "ProposalService::jurisdictionOf").</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class DebtJurisdictionResolver(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string DefaultCountry = "IT";

    /// <summary>Gets the jurisdiction of a customer: Swiss and Liechtenstein customers are Swiss, Italian, Sammarinese and Vatican ones Italian, any other follows the company.</summary>
    /// <param name="customerCountry">The country of the customer.</param>
    /// <param name="companyCountry">The country of the company.</param>
    /// <returns>The jurisdiction.</returns>
    public static string Of(string? customerCountry, string companyCountry)
    {
        var country = (customerCountry ?? string.Empty).ToUpperInvariant();
        return country switch
        {
            "CH" or "LI" => DebtJurisdictions.Switzerland,
            "IT" or "SM" or "VA" => DebtJurisdictions.Italy,
            _ => FollowsCompany(companyCountry),
        };
    }

    /// <summary>Gets the country of the company, Italy when it has none.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country.</returns>
    public async Task<string> CompanyCountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultCountry : tenant.Country.ToUpperInvariant();
    }

    private static string FollowsCompany(string companyCountry) =>
        string.Equals(companyCountry, "CH", StringComparison.OrdinalIgnoreCase) || string.Equals(companyCountry, "LI", StringComparison.OrdinalIgnoreCase)
            ? DebtJurisdictions.Switzerland
            : DebtJurisdictions.Italy;
}
