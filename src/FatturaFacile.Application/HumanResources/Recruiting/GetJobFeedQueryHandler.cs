// <copyright file="GetJobFeedQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetJobFeedQuery"/>.</summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Builds the feed.</param>
/// <param name="reader">Reads the configuration, for the company name.</param>
public sealed class GetJobFeedQueryHandler(CareersTenantResolver resolver, JobFeedBuilder feed, RecruitingConfigurationReader reader) : IRequestHandler<GetJobFeedQuery, JobFeedDto>
{
    /// <inheritdoc/>
    public Task<JobFeedDto> Handle(GetJobFeedQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobFeedDto> HandleCoreAsync(GetJobFeedQuery request, CancellationToken cancellationToken)
    {
        var careers = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var configuration = await reader.ViewAsync(careers.Settings, cancellationToken).ConfigureAwait(false);
        return await feed.JsonAsync(careers, configuration.Careers.CompanyName, PublicLocale.Of(request.Locale), cancellationToken).ConfigureAwait(false);
    }
}
