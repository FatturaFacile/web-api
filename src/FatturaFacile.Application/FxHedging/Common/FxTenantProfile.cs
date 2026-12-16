// <copyright file="FxTenantProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>Gives the jurisdiction and the reporting currency of the active company (Laravel "TenantProfile").</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class FxTenantProfile(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Loads the facts of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The facts: Italy and euro when the company states none.</returns>
    /// <exception cref="ForbiddenAccessException">No company is active.</exception>
    public async Task<FxTenantFacts> LoadAsync(CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } id)
        {
            throw FxHedgingErrors.TenantMissing();
        }

        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.TenantMissing();
        var country = string.IsNullOrWhiteSpace(tenant.Country) ? FxHedgingDefaults.Italy : tenant.Country.Trim().ToUpperInvariant();
        var currency = string.IsNullOrWhiteSpace(tenant.DefaultCurrency) ? FxHedgingDefaults.DefaultReportingCurrency : tenant.DefaultCurrency.Trim().ToUpperInvariant();
        return new FxTenantFacts(id, country, currency);
    }
}
