// <copyright file="GetJobFeedRssQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetJobFeedRssQuery"/>.</summary>
/// <param name="resolver">Finds the company of the slug.</param>
/// <param name="feed">Builds the feed.</param>
/// <param name="reader">Reads the configuration, for the company name.</param>
public sealed class GetJobFeedRssQueryHandler(CareersTenantResolver resolver, JobFeedBuilder feed, RecruitingConfigurationReader reader) : IRequestHandler<GetJobFeedRssQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(GetJobFeedRssQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(GetJobFeedRssQuery request, CancellationToken cancellationToken)
    {
        var careers = await resolver.ResolveAsync(request.Slug, cancellationToken).ConfigureAwait(false);
        var configuration = await reader.ViewAsync(careers.Settings, cancellationToken).ConfigureAwait(false);
        return await feed.RssAsync(careers, configuration.Careers.CompanyName, PublicLocale.Of(request.Locale), cancellationToken).ConfigureAwait(false);
    }
}
