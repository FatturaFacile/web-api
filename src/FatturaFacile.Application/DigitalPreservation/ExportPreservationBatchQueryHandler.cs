// <copyright file="ExportPreservationBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="ExportPreservationBatchQuery"/> through the export of the package of the batch, which checks the files first and writes the access log.</summary>
/// <param name="loader">The loader of the batches.</param>
/// <param name="sender">The sender.</param>
public sealed class ExportPreservationBatchQueryHandler(PreservationBatchLoader loader, ISender sender)
    : IRequestHandler<ExportPreservationBatchQuery, PreservationExportDto>
{
    /// <inheritdoc/>
    public Task<PreservationExportDto> Handle(ExportPreservationBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationExportDto> HandleCoreAsync(ExportPreservationBatchQuery request, CancellationToken cancellationToken)
    {
        var loaded = (await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var file = await sender.Send(new ExportPreservationPackageQuery(loaded.Package.Id, request.IpAddress), cancellationToken).ConfigureAwait(false);
        return file with { FileName = $"pdd-{loaded.Batch.BatchNumber}.zip" };
    }
}
