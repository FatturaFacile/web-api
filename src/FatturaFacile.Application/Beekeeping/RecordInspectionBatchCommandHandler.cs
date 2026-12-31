// <copyright file="RecordInspectionBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordInspectionBatchCommand"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="recorder">The inspection recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordInspectionBatchCommandHandler(
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    InspectionRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordInspectionBatchCommand, IReadOnlyList<HiveInspectionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<HiveInspectionDto>> Handle(RecordInspectionBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<HiveInspectionDto>> HandleCoreAsync(RecordInspectionBatchCommand request, CancellationToken cancellationToken)
    {
        if (request.ApiaryId is not { } apiaryId || request.HiveIds is not { Count: > 0 } requested)
        {
            throw BeekeepingErrors.BatchInspectionIncomplete();
        }

        if (!await apiaries.AnyAsync(a => a.Id == apiaryId, cancellationToken).ConfigureAwait(false))
        {
            throw BeekeepingErrors.UnknownApiary();
        }

        var ids = requested.OfType<Guid>().Distinct().ToList();
        var found = await hives.ListAsync(h => ids.Contains(h.Id), cancellationToken).ConfigureAwait(false);
        if (found.Count != ids.Count || ids.Count == 0)
        {
            throw BeekeepingErrors.UnknownHive();
        }

        var results = new List<HiveInspectionDto>(found.Count);

        // Hives of another apiary are ignored, like the legacy batch.
        foreach (var hive in found.Where(h => h.ApiaryId == apiaryId).OrderBy(h => h.Code, StringComparer.Ordinal))
        {
            results.Add(await recorder.RecordAsync(hive, request.Input, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return results;
    }
}
