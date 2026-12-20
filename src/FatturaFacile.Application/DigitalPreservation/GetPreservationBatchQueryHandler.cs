// <copyright file="GetPreservationBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="GetPreservationBatchQuery"/>; the reading is written in the access log.</summary>
/// <param name="loader">The loader of the batches.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="presenter">The presenter of the batches.</param>
/// <param name="logger">The access log.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPreservationBatchQueryHandler(
    PreservationBatchLoader loader,
    IRepository<PreservationItem> items,
    PreservationBatchPresenter presenter,
    PreservationAccessLogger logger,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetPreservationBatchQuery, PreservationBatchDto>
{
    /// <inheritdoc/>
    public Task<PreservationBatchDto> Handle(GetPreservationBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationBatchDto> HandleCoreAsync(GetPreservationBatchQuery request, CancellationToken cancellationToken)
    {
        var loaded = await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var packageId = loaded.Package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        await logger.RecordAsync(
            packageId,
            PreservationAccessLogger.ViewAction,
            request.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["batch_id"] = loaded.Batch.Id, ["items"] = rows.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(loaded.Batch, loaded.Package) with
        {
            Items = [.. rows.Select(r => mapper.Map<PreservationItemDto>(r) with { PackageStatus = loaded.Package.Status })],
        };
    }
}
