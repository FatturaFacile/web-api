// <copyright file="PreviewBulkImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="PreviewBulkImportCommand"/>.</summary>
/// <param name="reader">The operations.</param>
/// <param name="operations">The operation table.</param>
/// <param name="source">The file.</param>
/// <param name="pipeline">The pipeline.</param>
/// <param name="runner">The runner.</param>
/// <param name="texts">The texts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PreviewBulkImportCommandHandler(BulkOperationReader reader, IRepository<BulkOperation> operations, BulkImportSource source, BulkImportPipeline pipeline, BulkImportRunner runner, BulkTexts texts, IUnitOfWork unitOfWork) : IRequestHandler<PreviewBulkImportCommand, BulkPreviewDto>
{
    private const int DefaultSample = 20;

    /// <inheritdoc/>
    public Task<BulkPreviewDto> Handle(PreviewBulkImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkPreviewDto> PreviewAsync(
        BulkEntityDefinition entity,
        BulkImportOptions options,
        BulkSheet sheet,
        int sample,
        BulkDryRunSummary? dryRun,
        BulkOperationDto operation,
        CancellationToken cancellationToken)
    {
        var processor = await pipeline.ProcessorAsync(entity, sheet.Headers, options, cancellationToken).ConfigureAwait(false);
        var index = await BulkImportIndex.BuildAsync(pipeline.Adapter(entity.Key), entity, options.DedupeKey, cancellationToken).ConfigureAwait(false);
        var rows = sheet.Rows.Take(sample).Select(r => processor.Process(r.Number, r.Cells)).ToList();
        BulkImportPipeline.MarkDuplicates(index, rows);
        var previews = new List<BulkPreviewRowDto>();
        foreach (var row in rows)
        {
            var issues = new List<BulkPreviewIssueDto>();
            foreach (var issue in row.Issues)
            {
                var message = await texts.IssueAsync(issue.Code, issue.Parameters, cancellationToken).ConfigureAwait(false);
                issues.Add(new BulkPreviewIssueDto(issue.Column, issue.Field, issue.Code, issue.Severity, message));
            }

            previews.Add(new BulkPreviewRowDto(row.Number, row.Status, row.Raw, row.Display, issues, row.DuplicateOf == Guid.Empty ? null : row.DuplicateOf));
        }

        var summary = new BulkPreviewSummaryDto(
            rows.Count,
            rows.Count(r => string.Equals(r.Status, "valid", StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Status, "warning", StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Status, "error", StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Status, "duplicate", StringComparison.Ordinal)));
        var columns = sheet.Headers.Select(h => new BulkColumnDto(h, options.Mapping.GetValueOrDefault(h))).ToList();
        return new BulkPreviewDto(columns, previews, summary, dryRun, operation);
    }

    private async Task<BulkPreviewDto> HandleCoreAsync(PreviewBulkImportCommand request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        BulkImportSource.EnsurePending(operation);
        var options = await source.OptionsAsync(operation, request.Input, cancellationToken).ConfigureAwait(false);
        var entity = BulkEntityRegistry.Find(operation.EntityType)!;
        if (request.Input.FullDryRun)
        {
            await source.EnsureMappingAsync(entity, options, cancellationToken).ConfigureAwait(false);
        }

        var sheet = await source.ReadAsync(operation, options, cancellationToken).ConfigureAwait(false);
        var metadata = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson);
        metadata.Options = options;
        BulkDryRunSummary? dryRun = null;
        if (request.Input.FullDryRun)
        {
            await runner.ClearErrorsAsync(operation.Id, cancellationToken).ConfigureAwait(false);
            dryRun = await runner.DryRunAsync(operation.Id, entity, options, sheet, cancellationToken).ConfigureAwait(false);
            metadata.DryRun = dryRun;
            operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        }

        operation.MetadataJson = BulkJson.Serialize(metadata);
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var presented = await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
        return dryRun is null
            ? await PreviewAsync(entity, options, sheet, request.Input.SampleSize ?? DefaultSample, metadata.DryRun, presented, cancellationToken).ConfigureAwait(false)
            : new BulkPreviewDto([], [], new BulkPreviewSummaryDto(0, 0, 0, 0, 0), dryRun, presented);
    }
}
