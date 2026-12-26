// <copyright file="ExecuteBulkUpdateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="ExecuteBulkUpdateCommand"/> inside the request.</summary>
/// <param name="planner">The planner.</param>
/// <param name="adapters">The adapters.</param>
/// <param name="operations">The operations.</param>
/// <param name="errors">The rejected records.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="guard">The scope guard.</param>
/// <param name="reader">The operation reader.</param>
/// <param name="texts">The texts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per written table.")]
public sealed class ExecuteBulkUpdateCommandHandler(
    BulkUpdatePlanner planner,
    BulkRecordAdapters adapters,
    IRepository<BulkOperation> operations,
    IRepository<BulkOperationError> errors,
    IRepository<BulkOperationSnapshot> snapshots,
    BulkScopeGuard guard,
    BulkOperationReader reader,
    BulkTexts texts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ExecuteBulkUpdateCommand, BulkOperationDto>
{
    private const int MaxRecords = 20000;

    private const int ReasonLength = 160;

    /// <inheritdoc/>
    public Task<BulkOperationDto> Handle(ExecuteBulkUpdateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<BulkOperationDto> HandleCoreAsync(BulkUpdateInput input, CancellationToken cancellationToken)
    {
        var plan = await planner.PlanAsync(input, cancellationToken).ConfigureAwait(false);
        if (plan.Records.Count == 0)
        {
            throw await texts.RejectionAsync("ids", "empty_selection", cancellationToken).ConfigureAwait(false);
        }

        if (plan.Records.Count > MaxRecords)
        {
            throw await texts.RejectionAsync("ids", "too_many_rows", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["max"] = MaxRecords.ToString(CultureInfo.InvariantCulture) }).ConfigureAwait(false);
        }

        var id = await StartAsync(plan, input, cancellationToken).ConfigureAwait(false);
        var summary = await ApplyAsync(id, plan, cancellationToken).ConfigureAwait(false);

        var operation = await reader.GetAsync(id, cancellationToken).ConfigureAwait(false);
        var metadata = BulkJson.Deserialize<BulkOperationMetadata>(operation.MetadataJson);
        metadata.Summary = summary;
        operation.MetadataJson = BulkJson.Serialize(metadata);
        operation.Status = BulkOperationStatuses.Completed;
        operation.ProcessedRows = summary.Processed;
        operation.SuccessRows = summary.Updated;
        operation.ErrorRows = summary.Errors;
        operation.CompletedAt = DateTime.UtcNow;
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> StartAsync(BulkUpdatePlan plan, BulkUpdateInput input, CancellationToken cancellationToken)
    {
        var metadata = new BulkOperationMetadata
        {
            File = new BulkFileInfo(string.Empty, 0, "csv", ";", "UTF-8", ["id", "label"], plan.Records.Count),
            Selection = input with { Changes = null },
            Changes = [.. plan.Changes.Select(c => new BulkAppliedChange(c.Field.Name, c.Mode, c.Raw))],
            Scope = guard.Capture(plan.Entity.Key),
        };
        var operation = new BulkOperation
        {
            UserId = currentUser.UserId,
            Type = BulkOperationTypes.BulkUpdate,
            EntityType = plan.Entity.Key,
            Status = BulkOperationStatuses.Processing,
            TotalRows = plan.Records.Count,
            StartedAt = DateTime.UtcNow,
            MetadataJson = BulkJson.Serialize(metadata),
        };
        await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        unitOfWork.DiscardChanges();
        return operation.Id;
    }

    private async Task<BulkImportSummary> ApplyAsync(Guid operationId, BulkUpdatePlan plan, CancellationToken cancellationToken)
    {
        var adapter = adapters.For(plan.Entity.Key);
        var summary = new BulkImportSummary();
        var position = 0;
        foreach (var record in plan.Records)
        {
            position++;
            summary.Processed++;
            var (values, issues) = BulkUpdatePlanner.Compute(plan.Changes, record);
            if (issues.Count == 0)
            {
                try
                {
                    var change = await adapter.UpdateAsync(plan.Entity.Key, record.Id, values, cancellationToken).ConfigureAwait(false);
                    if (change is null)
                    {
                        summary.Unchanged++;
                    }
                    else
                    {
                        await snapshots.AddAsync(
                            new BulkOperationSnapshot
                            {
                                BulkOperationId = operationId,
                                EntityType = plan.Entity.Key,
                                RecordId = record.Id,
                                Sequence = position,
                                BeforeJson = BulkJson.Serialize(change.Before),
                                AfterJson = BulkJson.Serialize(change.After),
                            },
                            cancellationToken).ConfigureAwait(false);
                        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                        summary.Updated++;
                        summary.Success++;
                    }

                    unitOfWork.DiscardChanges();
                    continue;
                }
                catch (Exception exception) when (exception is DomainException or ArgumentException)
                {
                    unitOfWork.DiscardChanges();
                    var reason = exception.Message.Length > ReasonLength ? exception.Message[..ReasonLength] : exception.Message;
                    issues = [new BulkIssue(Column: null, Field: null, "write_failed", BulkQualityCatalog.Error, new Dictionary<string, string>(StringComparer.Ordinal) { ["reason"] = reason })];
                }
            }

            summary.Errors++;
            var raw = new Dictionary<string, string?>(StringComparer.Ordinal) { ["id"] = record.Id.ToString("D"), ["label"] = BulkLabels.Of(record) };
            await errors.AddAsync(
                new BulkOperationError { BulkOperationId = operationId, RowNumber = position, RawJson = BulkJson.Serialize(raw), IssuesJson = BulkJson.Serialize(issues) },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            unitOfWork.DiscardChanges();
        }

        return summary;
    }
}
