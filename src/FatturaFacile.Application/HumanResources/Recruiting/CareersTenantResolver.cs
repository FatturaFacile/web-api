// <copyright file="CareersTenantResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Finds the company of a public careers route: the route knows only the careers slug, so the settings are read across companies
/// (by the slug, of a page that is switched on) and the request then runs in the company that owns them.
/// </summary>
/// <param name="settings">The cross-company settings reader.</param>
/// <param name="tenantRecords">The companies.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class CareersTenantResolver(ICrossTenantReader<RecruitingCareersSettings> settings, IRepository<Tenant> tenantRecords, ITenantProvider tenants)
{
    /// <summary>Resolves a careers slug and makes its company the active one.</summary>
    /// <param name="slug">The careers slug, in any case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings and the company.</returns>
    public Task<CareersTenant> ResolveAsync(string? slug, CancellationToken cancellationToken) => ResolveCoreAsync(slug, cancellationToken);

    private async Task<CareersTenant> ResolveCoreAsync(string? slug, CancellationToken cancellationToken)
    {
        var wanted = slug?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(wanted))
        {
            throw RecruitingErrors.CareersPageNotFound();
        }

        var found = (await settings.ListAsync(x => x.CareersEnabled && x.CareersSlug == wanted, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RecruitingErrors.CareersPageNotFound();
        var tenantId = found.TenantId ?? throw RecruitingErrors.CareersPageNotFound();
        tenants.SetTenant(tenantId);
        var tenant = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return tenant is { Status: TenantStatus.Active } ? new CareersTenant(found, tenant) : throw RecruitingErrors.CareersPageNotFound();
    }
}
