// <copyright file="ListTrainingRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ListTrainingRecordsQuery"/>.</summary>
/// <param name="records">The records.</param>
/// <param name="courses">The courses.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTrainingRecordsQueryHandler(IRepository<TrainingRecord> records, IRepository<TrainingCourse> courses, IGridQuery gridQuery) : IRequestHandler<ListTrainingRecordsQuery, GridResult<TrainingRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TrainingRecordDto>> Handle(ListTrainingRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TrainingRecordDto>> HandleCoreAsync(ListTrainingRecordsQuery request, CancellationToken cancellationToken)
    {
        // A record whose course is gone went with it, as it does when it is completed
        var offered = courses.Query();
        var query = records.Query()
            .Where(x => offered.Any(c => c.Id == x.CourseId))
            .OrderByDescending(x => x.AssignedDate)
            .ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Records, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.RecordOf);
    }
}
