// <copyright file="DmsOcrRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the text of a version and keeps the result in its OCR job.</summary>
/// <param name="jobs">The OCR jobs.</param>
/// <param name="documents">The documents.</param>
/// <param name="reader">The vault reader.</param>
/// <param name="engine">The OCR engine.</param>
/// <param name="clock">The clock.</param>
public sealed class DmsOcrRunner(
    IRepository<DmsOcrJob> jobs,
    IRepository<DmsDocument> documents,
    DmsFileReader reader,
    IDmsOcrEngine engine,
    IDateTimeProvider clock)
{
    /// <summary>The reason given when the file of the version is not in the vault.</summary>
    public const string FileMissingReason = "file_missing";

    /// <summary>Runs the engine on a version; the job of the version is reused, so every run counts as an attempt. Nothing is saved.</summary>
    /// <param name="document">The document.</param>
    /// <param name="version">The version to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job.</returns>
    public Task<DmsOcrJob> RunAsync(DmsDocument document, DmsDocumentVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(version);
        return RunCoreAsync(document, version, cancellationToken);
    }

    private async Task<DmsOcrJob> RunCoreAsync(DmsDocument document, DmsDocumentVersion version, CancellationToken cancellationToken)
    {
        var job = (await jobs.ListAsync(j => j.DocumentVersionId == version.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = job is null;
        job ??= new DmsOcrJob { DocumentId = document.Id, DocumentVersionId = version.Id };
        job.Attempts++;
        job.StartedAt = clock.UtcNow;
        DmsOcrResult result;
        try
        {
            var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
            result = await engine.ReadAsync(file.Content, version.MimeType, cancellationToken).ConfigureAwait(false);
        }
        catch (EntityNotFoundException)
        {
            result = new DmsOcrResult(DmsPlainTextOcrEngine.NoEngine, PageCount: 0, Confidence: 0m, Text: null, FileMissingReason);
        }

        job.Engine = result.Engine;
        job.PageCount = result.PageCount;
        job.Confidence = result.Confidence;
        job.TextContent = result.Text;
        job.FailureReason = result.FailureReason;
        job.Status = result.FailureReason is null ? DmsOcrStatuses.Completed : DmsOcrStatuses.Failed;
        job.FinishedAt = clock.UtcNow;
        if (created)
        {
            await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            jobs.Update(job);
        }

        if (result.Text is not null && version.VersionNumber == document.CurrentVersion)
        {
            document.OcrText = result.Text;
            documents.Update(document);
        }

        return job;
    }
}
