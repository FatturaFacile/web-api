// <copyright file="ListPreservationItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the documents kept in the batches, in the order of the batches. The search is written in the access log.</summary>
/// <param name="items">The preserved documents.</param>
/// <param name="batches">The batches.</param>
/// <param name="logger">The access log.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListPreservationItemsQueryHandler(
    IRepository<PreservationItem> items,
    IRepository<PreservationBatch> batches,
    PreservationAccessLogger logger,
    IGridQuery gridQuery,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListPreservationItemsQuery, GridResult<PreservationBatchItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationBatchItemDto>> Handle(ListPreservationItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationBatchItemDto>> HandleCoreAsync(ListPreservationItemsQuery request, CancellationToken cancellationToken)
    {
        var batchQuery = batches.Query();
        if (request.BatchId is { } batchId)
        {
            batchQuery = batchQuery.Where(b => b.Id == batchId);
        }

        var packageIds = batchQuery.Select(b => b.PackageId);
        var query = items.Query().Where(i => packageIds.Contains(i.PackageId));
        if (request.Search is { Length: > 0 } search)
        {
            var text = search.ToLowerInvariant();
            query = query.Where(i =>
                i.FileName.ToLowerInvariant().Contains(text)
                || (i.DocumentNumber ?? string.Empty).ToLowerInvariant().Contains(text)
                || (i.CounterpartName ?? string.Empty).ToLowerInvariant().Contains(text));
        }

        var ordered = query.OrderBy(i => i.PackageId).ThenBy(i => i.Sequence).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PreservationListings.Items, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["batch_id"] = request.BatchId,
            ["search"] = request.Search,
            ["total"] = result.Page?.Total,
        };
        await logger.RecordAsync(packageId: null, PreservationAccessLogger.SearchAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(mapper.Map<PreservationBatchItemDto>);
        }

        var ids = page.Items.Select(i => i.PackageId).Distinct().ToArray();
        var owners = (await batches.ListAsync(b => ids.Contains(b.PackageId), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.PackageId);
        return result.Map(row =>
        {
            var view = mapper.Map<PreservationBatchItemDto>(row);
            return owners.TryGetValue(row.PackageId, out var batch)
                ? view with { BatchId = batch.Id, BatchNumber = batch.BatchNumber, BatchStatus = batch.Status }
                : view;
        });
    }
}
