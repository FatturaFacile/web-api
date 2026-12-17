// <copyright file="CheckReleaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="CheckReleaseQuery"/>.</summary>
/// <param name="inspections">The inspections.</param>
public sealed class CheckReleaseQueryHandler(IRepository<QualityInspection> inspections) : IRequestHandler<CheckReleaseQuery, ReleaseCheckDto>
{
    /// <inheritdoc />
    public Task<ReleaseCheckDto> Handle(CheckReleaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReleaseCheckDto> HandleCoreAsync(CheckReleaseQuery request, CancellationToken cancellationToken)
    {
        var (sourceType, sourceId) = (request.SourceType!, request.SourceId!.Value);
        var found = await inspections.ListAsync(
            i => i.SourceType == sourceType && i.SourceId == sourceId && i.BlocksRelease && i.Status != QualityInspectionVocabulary.Cancelled,
            cancellationToken).ConfigureAwait(false);
        List<BlockingInspectionDto> blocking = [.. found.OrderBy(i => i.Number, StringComparer.Ordinal).Select(i => new BlockingInspectionDto(i.Id, i.Number, i.Status, i.Result))];
        return new ReleaseCheckDto(blocking.Count == 0, blocking);
    }
}
