// <copyright file="ListJobOpeningsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListJobOpeningsQuery"/>.</summary>
/// <param name="openings">The openings.</param>
/// <param name="loader">Builds the views.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListJobOpeningsQueryHandler(IRepository<JobOpening> openings, JobOpeningLoader loader, IGridQuery gridQuery)
    : IRequestHandler<ListJobOpeningsQuery, GridResult<JobOpeningDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<JobOpeningDto>> Handle(ListJobOpeningsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JobOpeningDto>> HandleCoreAsync(ListJobOpeningsQuery request, CancellationToken cancellationToken)
    {
        var query = openings.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        if (request.DepartmentId is { } department)
        {
            query = query.Where(x => x.DepartmentId == department);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.ToLowerInvariant();
            query = query.Where(x => x.Reference.ToLowerInvariant().Contains(term) || x.LocationSite.ToLowerInvariant().Contains(term) || x.Translations.ToLowerInvariant().Contains(term));
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id), RecruitingListing.Openings, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(x => JobOpeningViews.OpeningOf(x, positionTitle: null, departmentName: null, applicationsCount: 0));
        }

        var views = (await loader.ViewAsync([.. page.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => views[x.Id]);
    }
}
