// <copyright file="GetPublicJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetPublicJobQuery"/>.</summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Reads the published openings.</param>
public sealed class GetPublicJobQueryHandler(CareersTenantResolver resolver, JobFeedBuilder feed) : IRequestHandler<GetPublicJobQuery, PublicJobDto>
{
    /// <inheritdoc/>
    public Task<PublicJobDto> Handle(GetPublicJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicJobDto> HandleCoreAsync(GetPublicJobQuery request, CancellationToken cancellationToken)
    {
        var careers = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var opening = await feed.PublicOneAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        var names = await feed.DepartmentNamesAsync([opening], cancellationToken).ConfigureAwait(false);
        return JobOpeningViews.PublicOf(opening, PublicLocale.Of(request.Locale), opening.DepartmentId is { } id ? names.GetValueOrDefault(id) : null, feed.JobUrl(careers.Settings.CareersSlug!, opening.Id));
    }
}
