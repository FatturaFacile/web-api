// <copyright file="EnqueueOcrExtractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>
/// Handles <see cref="EnqueueOcrExtractionCommand"/>: the document must be one the caller may see. A document that already has a job
/// that is not finished is not read twice: the job is returned.
/// </summary>
/// <param name="jobs">The jobs.</param>
/// <param name="access">The access rules of the document manager.</param>
/// <param name="finder">The document finder.</param>
/// <param name="starter">The job starter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EnqueueOcrExtractionCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    DmsAccess access,
    DmsDocumentFinder finder,
    OcrJobStarter starter,
    OcrJobPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EnqueueOcrExtractionCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(EnqueueOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OcrJobDto> HandleCoreAsync(EnqueueOcrExtractionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var documentId = request.DmsDocumentId!.Value;
        var document = await finder.RequireVisibleAsync(documentId, viewer, cancellationToken).ConfigureAwait(false);
        var open = (await jobs.ListAsync(j => j.DmsDocumentId == documentId, cancellationToken).ConfigureAwait(false))
            .Where(j => OcrJobStatuses.Inbox.Contains(j.Status, StringComparer.Ordinal))
            .OrderByDescending(j => j.CreatedAt)
            .FirstOrDefault();
        if (open is not null)
        {
            return presenter.Present(open);
        }

        var category = request.DocumentCategory ?? OcrDocumentCategories.SupplierInvoice;
        var job = await starter.StartAsync(document, OcrSourceChannels.Web, category, _ => { }, OcrAudit.Queued, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
