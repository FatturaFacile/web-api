// <copyright file="ListPreservationAuditLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="ListPreservationAuditLogsQuery"/> through the access log of the document trust module.</summary>
/// <param name="batches">The batches.</param>
/// <param name="sender">The sender.</param>
public sealed class ListPreservationAuditLogsQueryHandler(IRepository<PreservationBatch> batches, ISender sender)
    : IRequestHandler<ListPreservationAuditLogsQuery, GridResult<PreservationAccessLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PreservationAccessLogDto>> Handle(ListPreservationAuditLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PreservationAccessLogDto>> HandleCoreAsync(ListPreservationAuditLogsQuery request, CancellationToken cancellationToken)
    {
        Guid? packageId = null;
        if (request.BatchId is { } batchId)
        {
            var batch = await batches.GetByIdAsync(batchId, cancellationToken).ConfigureAwait(false) ?? throw BatchErrors.NotFound();
            packageId = batch.PackageId;
        }

        return await sender.Send(new ListPreservationAccessLogsQuery(request.Grid, packageId, request.Action), cancellationToken).ConfigureAwait(false);
    }
}
