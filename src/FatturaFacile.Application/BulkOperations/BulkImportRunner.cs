// <copyright file="BulkImportRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Runs an import or its full dry-run inside the transaction of the caller.</summary>
/// <param name="pipeline">The pipeline.</param>
/// <param name="errors">The rejected rows.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="reviews">The parked duplicates.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per written table.")]
public sealed class BulkImportRunner(
    BulkImportPipeline pipeline,
    IRepository<BulkOperationError> errors,
    IRepository<BulkOperationSnapshot> snapshots,
    IRepository<BulkDuplicateReview> reviews,
    IUnitOfWork unitOfWork)
{
    private const int ReasonLength = 160;

    /// <summary>Removes the rejected rows of an earlier dry-run.</summary>
    /// <param name="operationId">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ClearErrorsAsync(Guid operationId, CancellationToken cancellationToken)
    {
        foreach (var error in await errors.ListAsync(e => e.BulkOperationId == operationId, cancellationToken).ConfigureAwait(false))
        {
            errors.Remove(error);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        unitOfWork.DiscardChanges();
    }

    /// <summary>Checks every row without writing records.</summary>
    /// <param name="operationId">The operation.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="options">The options.</param>
    /// <param name="sheet">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<BulkDryRunSummary> DryRunAsync(Guid operationId, BulkEntityDefinition entity, BulkImportOptions options, BulkSheet sheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(sheet);
        return DryRunCoreAsync(operationId, entity, options, sheet, cancellationToken);
    }

    /// <summary>Writes every row, saving each with its snapshot.</summary>
    /// <param name="operationId">The operation.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="options">The options.</param>
    /// <param name="sheet">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counters.</returns>
    public Task<BulkImportSummary> ImportAsync(Guid operationId, BulkEntityDefinition entity, BulkImportOptions options, BulkSheet sheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(sheet);
        return ImportCoreAsync(operationId, entity, options, sheet, cancellationToken);
    }

    private static BulkOperationSnapshot Snapshot(Guid operationId, string entity, Guid recordId, int sequence, BulkChange? change) => new()
    {
        BulkOperationId = operationId,
        EntityType = entity,
        RecordId = recordId,
        Sequence = sequence,
        IsCreation = change is null,
        BeforeJson = change is null ? null : BulkJson.Serialize(change.Before),
        AfterJson = change is null ? null : BulkJson.Serialize(change.After),
    };

    private Task AddErrorAsync(Guid operationId, BulkRow row, CancellationToken cancellationToken) =>
        errors.AddAsync(
            new BulkOperationError
            {
                BulkOperationId = operationId,
                RowNumber = row.Number,
                RawJson = BulkJson.Serialize(row.Raw),
                IssuesJson = BulkJson.Serialize(row.Issues.Where(i => string.Equals(i.Severity, BulkQualityCatalog.Error, StringComparison.Ordinal)).ToList()),
            },
            cancellationToken);

    private async Task ApplyAsync(
        Guid operationId,
        BulkEntityDefinition entity,
        BulkImportOptions options,
        BulkRow row,
        Guid? matched,
        int sequence,
        BulkImportSummary summary,
        CancellationToken cancellationToken)
    {
        var adapter = pipeline.Adapter(entity.Key);
        row.DuplicateOf = matched;

        // Counters are raised only once the writes that may fail have passed.
        switch (matched is null ? BulkValueNames.CreateDuplicate : options.DedupeStrategy)
        {
            case BulkValueNames.UpdateExisting:
                var change = await adapter.UpdateAsync(entity.Key, matched!.Value, BulkImportPipeline.UpdateValues(entity, row.Values, options.UpdateMode), cancellationToken).ConfigureAwait(false);
                if (change is null)
                {
                    summary.Unchanged++;
                }
                else
                {
                    await snapshots.AddAsync(Snapshot(operationId, entity.Key, matched.Value, sequence, change), cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    summary.Updated++;
                }

                summary.Success++;
                break;
            case BulkValueNames.CreateDuplicate:
                row.CreatedId = await adapter.CreateAsync(entity.Key, row.Effective(), cancellationToken).ConfigureAwait(false);
                await snapshots.AddAsync(Snapshot(operationId, entity.Key, row.CreatedId, sequence, change: null), cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                summary.Created++;
                summary.Success++;
                break;
            case BulkValueNames.FlagForReview:
                await reviews.AddAsync(
                    new BulkDuplicateReview
                    {
                        BulkOperationId = operationId,
                        EntityType = entity.Key,
                        RowNumber = row.Number,
                        MatchedRecordId = matched!.Value,
                        MatchKey = options.DedupeKey!,
                        PayloadJson = BulkJson.Serialize(new BulkReviewPayload { Attributes = row.Values, Defaults = row.Defaults }),
                    },
                    cancellationToken).ConfigureAwait(false);
                summary.Flagged++;
                break;
            default:
                summary.Skipped++;
                break;
        }

        summary.Duplicates += matched is null ? 0 : 1;
    }

    private async Task<BulkDryRunSummary> DryRunCoreAsync(Guid operationId, BulkEntityDefinition entity, BulkImportOptions options, BulkSheet sheet, CancellationToken cancellationToken)
    {
        var processor = await pipeline.ProcessorAsync(entity, sheet.Headers, options, cancellationToken).ConfigureAwait(false);
        var index = await BulkImportIndex.BuildAsync(pipeline.Adapter(entity.Key), entity, options.DedupeKey, cancellationToken).ConfigureAwait(false);
        var rows = sheet.Rows.Select(r => processor.Process(r.Number, r.Cells)).ToList();
        BulkImportPipeline.MarkDuplicates(index, rows);
        foreach (var row in rows.Where(r => r.HasErrors))
        {
            await AddErrorAsync(operationId, row, cancellationToken).ConfigureAwait(false);
        }

        return new BulkDryRunSummary(
            rows.Count,
            rows.Count(r => string.Equals(r.Status, "valid", StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Status, "warning", StringComparison.Ordinal)),
            rows.Count(r => r.HasErrors),
            rows.Count(r => string.Equals(r.Status, "duplicate", StringComparison.Ordinal)));
    }

    private async Task<BulkImportSummary> ImportCoreAsync(Guid operationId, BulkEntityDefinition entity, BulkImportOptions options, BulkSheet sheet, CancellationToken cancellationToken)
    {
        var adapter = pipeline.Adapter(entity.Key);
        var processor = await pipeline.ProcessorAsync(entity, sheet.Headers, options, cancellationToken).ConfigureAwait(false);
        var index = await BulkImportIndex.BuildAsync(adapter, entity, options.DedupeKey, cancellationToken).ConfigureAwait(false);
        var summary = new BulkImportSummary();
        var sequence = 0;
        foreach (var source in sheet.Rows)
        {
            var row = processor.Process(source.Number, source.Cells);
            summary.Processed++;
            summary.Warnings += row.HasWarnings ? 1 : 0;
            if (!row.HasErrors)
            {
                try
                {
                    var signature = index?.Signature(row.Effective());
                    await ApplyAsync(operationId, entity, options, row, index?.Find(signature), sequence++, summary, cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    unitOfWork.DiscardChanges();
                    if (row.DuplicateOf is null && index is not null)
                    {
                        index.Add(signature, row.CreatedId);
                    }

                    continue;
                }
                catch (Exception exception) when (exception is DomainException or ArgumentException)
                {
                    unitOfWork.DiscardChanges();
                    var reason = exception.Message.Length > ReasonLength ? exception.Message[..ReasonLength] : exception.Message;
                    row.Issues.Add(new BulkIssue(Column: null, Field: null, "write_failed", BulkQualityCatalog.Error, new Dictionary<string, string>(StringComparer.Ordinal) { ["reason"] = reason }));
                }
            }

            summary.Errors++;
            await AddErrorAsync(operationId, row, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            unitOfWork.DiscardChanges();
        }

        return summary;
    }
}
