// <copyright file="CaptureOcrDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>
/// Handles <see cref="CaptureOcrDocumentCommand"/>: the pictures are filed as a document of the document manager and read. A device that
/// sends a capture again with the same client reference gets the job that exists, so a retry never files the page twice.
/// </summary>
/// <param name="jobs">The jobs.</param>
/// <param name="documents">The documents.</param>
/// <param name="writer">The document writer of the document manager.</param>
/// <param name="starter">The job starter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CaptureOcrDocumentCommandHandler(
    IRepository<OcrExtractionJob> jobs,
    IRepository<DmsDocument> documents,
    DmsDocumentWriter writer,
    OcrJobStarter starter,
    OcrJobPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CaptureOcrDocumentCommand, OcrJobDto>
{
    /// <inheritdoc/>
    public Task<OcrJobDto> Handle(CaptureOcrDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static OcrPageImage Describe(DmsUpload page)
    {
        _ = OcrPageBundler.TryDescribe(page, out var image);
        return image!;
    }

    private async Task<OcrJobDto> HandleCoreAsync(CaptureOcrDocumentCommand request, CancellationToken cancellationToken)
    {
        if (request.ClientReference is { } reference)
        {
            var existing = (await jobs.ListAsync(j => j.ClientReference == reference, cancellationToken).ConfigureAwait(false)).OrderBy(j => j.Id).FirstOrDefault();
            if (existing is not null)
            {
                return presenter.Present(existing);
            }
        }

        var now = clock.UtcNow;
        var stamp = now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var upload = request.Pages is { Count: > 0 } pages
            ? new DmsUpload($"capture-{stamp}.pdf", OcrPageBundler.ToPdf([.. pages.Select(Describe)]))
            : request.File!;
        var title = request.Pages is { Count: > 0 }
            ? string.Create(CultureInfo.InvariantCulture, $"Capture {now:yyyy-MM-dd HH:mm}")
            : Path.GetFileNameWithoutExtension(DmsFileRules.NameOf(upload.FileName));
        var created = await writer.CreateAsync(
            new DmsNewDocument(
                title,
                DocumentType: null,
                FolderId: null,
                IsConfidential: null,
                AllowDuplicate: false,
                upload,
                DmsFileRules.ContentTypeOf(upload, OcrFileRules.CaptureFile)!,
                new DmsVersionInfo(Comment: null, DmsSources.Capture),
                DmsAudit.Captured),
            cancellationToken).ConfigureAwait(false);
        var document = (await documents.GetByIdAsync(created.Id, cancellationToken).ConfigureAwait(false))!;
        var job = await starter.StartAsync(
            document,
            OcrSourceChannels.Capture,
            request.DocumentCategory ?? OcrDocumentCategories.SupplierInvoice,
            item =>
            {
                item.ClientReference = request.ClientReference;
                item.Device = request.Device;
                item.CapturedAt = request.CapturedAt;
            },
            OcrAudit.Captured,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }

}
