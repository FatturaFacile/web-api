// <copyright file="ListPublicJobsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListPublicJobsQuery"/>.</summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Reads the published openings.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPublicJobsQueryHandler(CareersTenantResolver resolver, JobFeedBuilder feed, IGridQuery gridQuery) : IRequestHandler<ListPublicJobsQuery, GridResult<PublicJobDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PublicJobDto>> Handle(ListPublicJobsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PublicJobDto>> HandleCoreAsync(ListPublicJobsQuery request, CancellationToken cancellationToken)
    {
        var careers = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var slug = careers.Settings.CareersSlug!;
        var locale = PublicLocale.Of(request.Locale) ?? RecruitingLocales.English;
        var query = feed.PublicQuery();
        if (request.DepartmentId is { } department)
        {
            query = query.Where(x => x.DepartmentId == department);
        }

        if (!string.IsNullOrEmpty(request.EmploymentType))
        {
            var type = request.EmploymentType;
            query = query.Where(x => x.EmploymentType == type);
        }

        if (!string.IsNullOrEmpty(request.LocationSite))
        {
            var site = request.LocationSite.ToLowerInvariant();
            query = query.Where(x => x.LocationSite.ToLowerInvariant() == site);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.ToLowerInvariant();
            query = query.Where(x => x.Reference.ToLowerInvariant().Contains(term) || x.LocationSite.ToLowerInvariant().Contains(term) || x.Translations.ToLowerInvariant().Contains(term));
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.PublishedAt).ThenByDescending(x => x.Id), RecruitingListing.Openings, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var names = await feed.DepartmentNamesAsync(result.Page?.Items ?? [], cancellationToken).ConfigureAwait(false);
        return result.Map(x => JobOpeningViews.PublicOf(x, locale, x.DepartmentId is { } id ? names.GetValueOrDefault(id) : null, feed.JobUrl(slug, x.Id)));
    }
}
