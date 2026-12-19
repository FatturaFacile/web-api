// <copyright file="UpdateRecruitingConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="UpdateRecruitingConfigurationCommand"/>: this is the one place the settings row of the company is written.</summary>
/// <param name="settings">The settings.</param>
/// <param name="reader">Reads the configuration.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRecruitingConfigurationCommandHandler(IRepository<RecruitingCareersSettings> settings, RecruitingConfigurationReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRecruitingConfigurationCommand, RecruitingConfigurationDto>
{
    /// <inheritdoc/>
    public Task<RecruitingConfigurationDto> Handle(UpdateRecruitingConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyCareers(RecruitingCareersSettings row, CareersSettingsInput careers)
    {
        if (careers.Enabled.HasValue)
        {
            row.CareersEnabled = careers.Enabled.Value == true;
        }

        if (careers.Slug.HasValue)
        {
            row.CareersSlug = string.IsNullOrEmpty(careers.Slug.Value) ? null : careers.Slug.Value.ToLowerInvariant();
        }

        if (careers.CompanyName.HasValue)
        {
            row.CompanyName = careers.CompanyName.Value;
        }

        if (careers.Intro.HasValue)
        {
            row.Intro = Locales(careers.Intro.Value);
        }

        if (careers.PrivacyNotice.HasValue)
        {
            row.PrivacyNotice = Locales(careers.PrivacyNotice.Value);
        }

        if (careers.PrivacyPolicyUrl.HasValue)
        {
            row.PrivacyPolicyUrl = careers.PrivacyPolicyUrl.Value;
        }

        if (careers.ConsentTextVersion.Or(fallback: null) is { Length: > 0 } version)
        {
            row.ConsentTextVersion = version;
        }
    }

    private static string Locales(IReadOnlyDictionary<string, string?>? texts)
    {
        var kept = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var locale in RecruitingLocales.All)
        {
            if (texts?.GetValueOrDefault(locale) is { } text)
            {
                kept[locale] = text;
            }
        }

        return System.Text.Json.JsonSerializer.Serialize(kept);
    }

    private async Task<RecruitingConfigurationDto> HandleCoreAsync(UpdateRecruitingConfigurationCommand request, CancellationToken cancellationToken)
    {
        var row = await reader.RowAsync(cancellationToken).ConfigureAwait(false);
        var isNew = row is null;
        row ??= new RecruitingCareersSettings();
        if (request.Careers.Or(fallback: null) is { } careers)
        {
            ApplyCareers(row, careers);
        }

        if (request.RetentionMonths.Or(fallback: null) is { } months)
        {
            row.RetentionDefaultMonths = months;
        }

        if (request.PipelineStages.Or(fallback: null) is { } stages)
        {
            row.Pipeline = RecruitingPipelineConfig.Apply(row.Pipeline, stages);
        }

        if (row.CareersEnabled && string.IsNullOrEmpty(row.CareersSlug))
        {
            throw new ValidationException([new ValidationFailure("careers.slug", "A careers slug is required to enable the public careers page.")]);
        }

        if (isNew)
        {
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ViewAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
