// <copyright file="ListRecruitingEmailTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListRecruitingEmailTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="settings">The settings of the company, which switch stages off.</param>
public sealed class ListRecruitingEmailTemplatesQueryHandler(IRepository<RecruitingEmailTemplate> templates, IRepository<RecruitingCareersSettings> settings)
    : IRequestHandler<ListRecruitingEmailTemplatesQuery, IReadOnlyList<RecruitingEmailTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RecruitingEmailTemplateDto>> Handle(ListRecruitingEmailTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RecruitingEmailTemplateDto>> HandleCoreAsync(ListRecruitingEmailTemplatesQuery request, CancellationToken cancellationToken)
    {
        var stage = request.Stage is { } s && ApplicationStages.All.Contains(s, StringComparer.Ordinal) ? s : null;
        var locale = request.Locale is { } l && RecruitingLocales.All.Contains(l, StringComparer.Ordinal) ? l : null;
        var stored = (await templates.ListAsync(x => (stage == null || x.Stage == stage) && (locale == null || x.Locale == locale), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => (x.Stage, x.Locale))
            .ToDictionary(x => x.Key, x => x.First());
        var switches = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Pipeline;
        var listed = new List<RecruitingEmailTemplateDto>();
        foreach (var candidateStage in ApplicationStages.All.Where(x => stage is null || string.Equals(x, stage, StringComparison.Ordinal)))
        {
            foreach (var candidateLocale in RecruitingLocales.All.Where(x => locale is null || string.Equals(x, locale, StringComparison.Ordinal)))
            {
                listed.Add(stored.TryGetValue((candidateStage, candidateLocale), out var template)
                    ? RecruitingEmailTemplateViews.StoredOf(template)
                    : RecruitingEmailTemplateViews.DefaultOf(candidateStage, candidateLocale, RecruitingStageSwitches.IsEnabled(switches, candidateStage)));
            }
        }

        return listed;
    }
}
