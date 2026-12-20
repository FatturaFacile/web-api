// <copyright file="OcrJobStarter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Creates the extraction job of a document and reads the document.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="pipeline">The engines.</param>
/// <param name="audit">The audit writer.</param>
public sealed class OcrJobStarter(IRepository<OcrExtractionJob> jobs, OcrPipeline pipeline, OcrAudit audit)
{
    /// <summary>Creates a job, reads its document and adds the job; nothing is saved.</summary>
    /// <param name="document">The document to read.</param>
    /// <param name="channel">Where the document came from, see <see cref="OcrSourceChannels"/>.</param>
    /// <param name="category">The kind of document, see <see cref="OcrDocumentCategories"/>.</param>
    /// <param name="describe">Sets what the channel knows about the job.</param>
    /// <param name="auditAction">The action written in the audit trail.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job, ready for review or failed.</returns>
    public Task<OcrExtractionJob> StartAsync(
        DmsDocument document,
        string channel,
        string category,
        Action<OcrExtractionJob> describe,
        string auditAction,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(describe);
        return StartCoreAsync(document, channel, category, describe, auditAction, cancellationToken);
    }

    private async Task<OcrExtractionJob> StartCoreAsync(
        DmsDocument document,
        string channel,
        string category,
        Action<OcrExtractionJob> describe,
        string auditAction,
        CancellationToken cancellationToken)
    {
        var job = new OcrExtractionJob { DmsDocumentId = document.Id, SourceChannel = channel, DocumentCategory = category };
        describe(job);
        await pipeline.RunAsync(job, document, cancellationToken).ConfigureAwait(false);
        await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        await audit.AppendJobAsync(
            auditAction,
            job,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["dms_document_id"] = document.Id,
                ["status"] = job.Status,
                ["source_channel"] = channel,
                ["ocr_provider_used"] = job.OcrProviderUsed,
            },
            cancellationToken).ConfigureAwait(false);
        return job;
    }
}
