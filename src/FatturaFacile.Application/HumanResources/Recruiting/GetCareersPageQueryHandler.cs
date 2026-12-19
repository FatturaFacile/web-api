// <copyright file="GetCareersPageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="GetCareersPageQuery"/>: the public route knows only the careers slug, so only the settings are read across
/// companies (by the slug, of a page that is switched on) and the request then runs in the company that owns them.
/// </summary>
/// <param name="settings">The cross-company settings reader.</param>
/// <param name="tenantRecords">The companies.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class GetCareersPageQueryHandler(ICrossTenantReader<RecruitingCareersSettings> settings, IRepository<Tenant> tenantRecords, ITenantProvider tenants)
    : IRequestHandler<GetCareersPageQuery, CareersPageDto>
{
    /// <inheritdoc/>
    public Task<CareersPageDto> Handle(GetCareersPageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CareersPageDto> HandleCoreAsync(GetCareersPageQuery request, CancellationToken cancellationToken)
    {
        var slug = request.Slug?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(slug))
        {
            throw RecruitingErrors.CareersPageNotFound();
        }

        var found = (await settings.ListAsync(x => x.CareersEnabled && x.CareersSlug == slug, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RecruitingErrors.CareersPageNotFound();
        var tenantId = found.TenantId ?? throw RecruitingErrors.CareersPageNotFound();
        tenants.SetTenant(tenantId);
        var tenant = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (tenant is null || tenant.Status != TenantStatus.Active)
        {
            throw RecruitingErrors.CareersPageNotFound();
        }

        var locale = request.Locale is { } asked && RecruitingLocales.All.Contains(asked, StringComparer.Ordinal) ? asked : null;
        var written = CareersTexts.Read(found.Intro).Keys.ToHashSet(StringComparer.Ordinal);
        var available = RecruitingLocales.All.Where(written.Contains).ToList();
        return new CareersPageDto
        {
            CompanyName = string.IsNullOrWhiteSpace(found.CompanyName) ? tenant.Name : found.CompanyName.Trim(),
            Intro = CareersTexts.Localized(found.Intro, locale),
            PrivacyNotice = CareersTexts.Localized(found.PrivacyNotice, locale),
            PrivacyPolicyUrl = found.PrivacyPolicyUrl,
            ConsentTextVersion = found.ConsentTextVersion,
            AvailableLocales = available.Count > 0 ? available : [RecruitingLocales.English],
            RetentionMonths = found.RetentionDefaultMonths,
        };
    }
}
