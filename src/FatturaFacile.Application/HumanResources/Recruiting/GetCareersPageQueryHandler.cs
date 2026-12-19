// <copyright file="GetCareersPageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="GetCareersPageQuery"/>: the public route knows only the careers slug, so the company is found from it and the
/// request then runs in that company. The languages offered are those the published openings are written in.
/// </summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Lists the published openings.</param>
public sealed class GetCareersPageQueryHandler(CareersTenantResolver resolver, JobFeedBuilder feed)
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
        var (found, tenant) = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var locale = request.Locale is { } asked && RecruitingLocales.All.Contains(asked, StringComparer.Ordinal) ? asked : null;
        var used = (await feed.PublicListAsync(cancellationToken).ConfigureAwait(false))
            .SelectMany(x => JobOpeningTexts.Languages(x.PublishedLanguages))
            .ToHashSet(StringComparer.Ordinal);
        if (used.Count == 0)
        {
            used = new HashSet<string>(CareersTexts.Read(found.Intro).Keys, StringComparer.Ordinal);
        }

        var available = RecruitingLocales.All.Where(used.Contains).ToList();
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
