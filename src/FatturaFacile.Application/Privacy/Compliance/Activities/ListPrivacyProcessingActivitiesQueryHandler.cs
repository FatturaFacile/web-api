// <copyright file="ListPrivacyProcessingActivitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// Handles <see cref="ListPrivacyProcessingActivitiesQuery"/>.
/// </summary>
/// <param name="activities">The activity repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPrivacyProcessingActivitiesQueryHandler(IRepository<PrivacyProcessingActivity> activities, IMapper mapper)
    : IRequestHandler<ListPrivacyProcessingActivitiesQuery, IReadOnlyList<PrivacyProcessingActivityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyProcessingActivityDto>> Handle(ListPrivacyProcessingActivitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyProcessingActivityDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await activities.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).Select(mapper.Map<PrivacyProcessingActivityDto>)];
    }
}
