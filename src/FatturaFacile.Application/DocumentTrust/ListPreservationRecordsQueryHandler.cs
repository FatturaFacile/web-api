// <copyright file="ListPreservationRecordsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListPreservationRecordsQuery"/>.</summary>
/// <param name="records">The preservation records.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPreservationRecordsQueryHandler(IRepository<PreservationRecord> records, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPreservationRecordsQuery, GridResult<PreservationRecordDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationRecordDto>> Handle(ListPreservationRecordsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationRecordDto>> HandleCoreAsync(ListPreservationRecordsQuery request, CancellationToken cancellationToken)
    {
        var documentId = request.DocumentId!.Value;
        var ordered = records.Query().Where(r => r.DocumentId == documentId).OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.Records, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PreservationRecordDto>);
    }
}
