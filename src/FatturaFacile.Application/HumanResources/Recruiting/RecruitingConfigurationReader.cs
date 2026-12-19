// <copyright file="RecruitingConfigurationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads the recruiting configuration of the company, which is the module defaults until the company saves its own.</summary>
/// <param name="settings">The settings.</param>
/// <param name="tenantRecords">The companies.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RecruitingConfigurationReader(IRepository<RecruitingCareersSettings> settings, IRepository<Tenant> tenantRecords, ITenantProvider tenants)
{
    /// <summary>Loads the settings row of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> when the company never saved any.</returns>
    public async Task<RecruitingCareersSettings?> RowAsync(CancellationToken cancellationToken) =>
        (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Shows the configuration of the company.</summary>
    /// <param name="row">The settings row, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    public Task<RecruitingConfigurationDto> ViewAsync(RecruitingCareersSettings? row, CancellationToken cancellationToken) => ViewCoreAsync(row, cancellationToken);

    private async Task<RecruitingConfigurationDto> ViewCoreAsync(RecruitingCareersSettings? row, CancellationToken cancellationToken)
    {
        var name = row?.CompanyName?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            var tenant = tenants.TenantId is { } id ? await tenantRecords.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
            name = tenant?.Name ?? string.Empty;
        }

        return new RecruitingConfigurationDto
        {
            Careers = new CareersConfigurationDto
            {
                Enabled = row?.CareersEnabled ?? false,
                Slug = row?.CareersSlug,
                CompanyName = name,
                Intro = CareersTexts.Read(row?.Intro),
                PrivacyNotice = CareersTexts.Read(row?.PrivacyNotice),
                PrivacyPolicyUrl = row?.PrivacyPolicyUrl,
                ConsentTextVersion = row?.ConsentTextVersion ?? RecruitingCareersSettings.DefaultConsentTextVersion,
            },
            Retention = new RetentionConfigurationDto { DefaultMonths = row?.RetentionDefaultMonths ?? RecruitingCareersSettings.DefaultRetentionMonths },
            Pipeline = new PipelineConfigurationDto { Stages = RecruitingPipelineConfig.Stages(row?.Pipeline) },
        };
    }
}
