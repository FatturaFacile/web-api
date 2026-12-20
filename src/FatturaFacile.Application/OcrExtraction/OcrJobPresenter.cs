// <copyright file="OcrJobPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Builds the jobs the API returns.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="versions">The versions of the documents.</param>
/// <param name="signer">The signer of the links.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings of the extraction.</param>
public sealed class OcrJobPresenter(
    IMapper mapper,
    IRepository<DmsDocumentVersion> versions,
    ReportLinkSigner signer,
    IDateTimeProvider clock,
    IOptions<OcrExtractionOptions> options)
{
    /// <summary>The path of the signed download of a source file, without the job.</summary>
    public const string DownloadPath = "/api/v1/ocr-inbox-downloads/";

    /// <summary>Presents a job.</summary>
    /// <param name="job">The job.</param>
    /// <returns>The job for the client.</returns>
    public OcrJobDto Present(OcrExtractionJob job)
    {
        ArgumentNullException.ThrowIfNull(job);
        return mapper.Map<OcrJobDto>(job);
    }

    /// <summary>Presents a job with what was read and the link to its source file.</summary>
    /// <param name="job">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail of the job.</returns>
    public Task<OcrJobDetailDto> PresentDetailAsync(OcrExtractionJob job, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(job);
        return PresentDetailCoreAsync(job, cancellationToken);
    }

    private async Task<OcrJobDetailDto> PresentDetailCoreAsync(OcrExtractionJob job, CancellationToken cancellationToken)
    {
        var documentId = job.DmsDocumentId;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();
        var expires = clock.UtcNow.AddMinutes(options.Value.DownloadLinkMinutes);
        return new OcrJobDetailDto
        {
            Job = Present(job),
            Extracted = OcrJson.Parse(job.ExtractedJson),
            Draft = OcrJson.ParseOptional(job.DraftJson),
            Reviewed = OcrJson.ParseOptional(job.ReviewedJson),
            FileName = version?.OriginalName,
            MimeType = version?.MimeType,
            SourceUrl = version is null ? null : signer.Sign(DownloadPath + job.Id.ToString("D"), query: null, expires),
            ClientReference = job.ClientReference,
            Device = job.Device,
            CapturedAt = job.CapturedAt,
            SenderEmail = job.SenderEmail,
            RejectionReason = job.RejectionReason,
            Attempts = job.Attempts,
        };
    }
}
