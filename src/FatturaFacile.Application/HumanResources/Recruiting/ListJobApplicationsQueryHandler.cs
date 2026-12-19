// <copyright file="ListJobApplicationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListJobApplicationsQuery"/>.</summary>
/// <param name="applications">The applications.</param>
/// <param name="stages">The stages.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListJobApplicationsQueryHandler(IRepository<JobApplication> applications, IRepository<PipelineStage> stages, ISecretProtector protector, IGridQuery gridQuery)
    : IRequestHandler<ListJobApplicationsQuery, GridResult<JobApplicationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<JobApplicationDto>> Handle(ListJobApplicationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JobApplicationDto>> HandleCoreAsync(ListJobApplicationsQuery request, CancellationToken cancellationToken)
    {
        var query = applications.Query();
        if (request.JobPostingId is { } postingId)
        {
            query = query.Where(x => x.JobPostingId == postingId);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id), RecruitingListing.Applications, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var byId = (await stages.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => RecruitingViews.ApplicationOf(x, byId.GetValueOrDefault(x.PipelineStageId), protector));
    }
}
