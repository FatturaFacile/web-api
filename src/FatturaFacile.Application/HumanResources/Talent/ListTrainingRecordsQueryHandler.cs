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
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTrainingRecordsQueryHandler(IRepository<TrainingRecord> records, IGridQuery gridQuery) : IRequestHandler<ListTrainingRecordsQuery, GridResult<TrainingRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TrainingRecordDto>> Handle(ListTrainingRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TrainingRecordDto>> HandleCoreAsync(ListTrainingRecordsQuery request, CancellationToken cancellationToken)
    {
        var query = records.Query().OrderByDescending(x => x.AssignedDate).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Records, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.RecordOf);
    }
}
