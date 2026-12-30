// <copyright file="DssDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The legal entities of the tenant: its companies and itself for what has no company.</summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="TenantName">The tenant name.</param>
/// <param name="TenantCurrency">The functional currency of the tenant.</param>
/// <param name="Companies">The companies by identifier.</param>
public sealed record DssDirectory(Guid TenantId, string TenantName, string TenantCurrency, IReadOnlyDictionary<Guid, (string Name, string Currency)> Companies)
{
    /// <summary>The functional currency of an entity.</summary>
    /// <param name="legalEntityId">The entity.</param>
    /// <returns>The currency.</returns>
    public string CurrencyOf(Guid legalEntityId) => Companies.TryGetValue(legalEntityId, out var company) ? company.Currency : TenantCurrency;

    /// <summary>The name of an entity.</summary>
    /// <param name="legalEntityId">The entity.</param>
    /// <returns>The name.</returns>
    public string NameOf(Guid legalEntityId) => Companies.TryGetValue(legalEntityId, out var company) ? company.Name : TenantName;
}
