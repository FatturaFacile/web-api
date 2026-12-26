// <copyright file="MergeBulkRecordsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="MergeBulkRecordsCommand"/>: all or nothing inside one transaction.</summary>
/// <param name="adapters">The adapters.</param>
/// <param name="references">The reference inspector.</param>
/// <param name="operations">The operations.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="guard">The scope guard.</param>
/// <param name="reader">The operation reader.</param>
/// <param name="texts">The texts.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A merge touches several ports.")]
public sealed class MergeBulkRecordsCommandHandler(
    BulkRecordAdapters adapters,
    IBulkReferenceInspector references,
    IRepository<BulkOperation> operations,
    IRepository<BulkOperationSnapshot> snapshots,
    BulkScopeGuard guard,
    BulkOperationReader reader,
    BulkTexts texts,
    ITenantProvider tenant,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<MergeBulkRecordsCommand, BulkMergeResult>
{
    /// <summary>The entities whose references sit on posted accounting records: only unused codes are merged.</summary>
    private static readonly string[] UnusedOnly = ["chart_of_accounts", "vat_codes"];

    private static readonly string[] ParentColumns = ["parent_id", "parent_account_id"];

    /// <inheritdoc/>
    public Task<BulkMergeResult> Handle(MergeBulkRecordsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private static Dictionary<string, string?> Changes(
        BulkEntityDefinition entity,
        BulkRecord survivor,
        IReadOnlyList<BulkRecord> duplicates,
        IReadOnlyDictionary<string, string>? choices)
    {
        var changes = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var field in entity.Fields)
        {
            var current = survivor.Values.GetValueOrDefault(field.Column);
            var value = current;
            if (choices?.TryGetValue(field.Name, out var chosen) == true)
            {
                var source = duplicates.FirstOrDefault(d => d.Id == Guid.Parse(chosen)) ?? survivor;
                value = source.Values.GetValueOrDefault(field.Column);
            }
            else if (string.IsNullOrEmpty(current))
            {
                value = duplicates.Select(d => d.Values.GetValueOrDefault(field.Column)).FirstOrDefault(v => !string.IsNullOrEmpty(v));
            }

            if (!string.Equals(value, current, StringComparison.Ordinal))
            {
                changes[field.Column] = value;
            }
        }

        return changes;
    }

    private static void EnsureUnrelated(IReadOnlyList<BulkRecord> records, IReadOnlyCollection<Guid> merged)
    {
        var parents = records.ToDictionary(
            r => r.Id,
            r => ParentColumns.Select(c => Guid.TryParse(r.Values.GetValueOrDefault(c), out var id) ? id : (Guid?)null).FirstOrDefault(p => p is not null));
        foreach (var start in merged)
        {
            var seen = new HashSet<Guid>();
            for (var current = parents.GetValueOrDefault(start); current is { } next && seen.Add(next); current = parents.GetValueOrDefault(next))
            {
                // Merging a record with its own ancestor would close a loop.
                if (merged.Contains(next))
                {
                    throw BulkTexts.Conflict("merge_hierarchy");
                }
            }
        }
    }

    private async Task<BulkMergeResult> HandleCoreAsync(BulkMergeInput input, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(input.Entity)!;
        if (!entity.Importable)
        {
            throw await texts.RejectionAsync("entity", "entity_not_updatable", cancellationToken).ConfigureAwait(false);
        }

        var survivorId = Guid.Parse(input.SurvivorId!);
        List<Guid> duplicateIds = [.. input.DuplicateIds!.Select(Guid.Parse).Where(i => i != survivorId).Distinct()];
        if (duplicateIds.Count == 0)
        {
            throw await texts.RejectionAsync("duplicate_ids", "no_duplicates_selected", cancellationToken).ConfigureAwait(false);
        }

        // Only the records of this tenant (and company) are listed: anything else is unknown.
        var adapter = adapters.For(entity.Key);
        var records = await adapter.ListAsync(entity.Key, cancellationToken).ConfigureAwait(false);
        var byId = records.ToDictionary(r => r.Id);
        if (!byId.TryGetValue(survivorId, out var survivor) || !duplicateIds.TrueForAll(byId.ContainsKey))
        {
            throw await texts.RejectionAsync("survivor_id", "records_not_found", cancellationToken).ConfigureAwait(false);
        }

        HashSet<Guid> merged = [survivorId, .. duplicateIds];
        foreach (var (field, record) in input.FieldChoices ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            if (entity.Field(field) is null || !Guid.TryParse(record, out var id) || !merged.Contains(id))
            {
                throw await texts.RejectionAsync("field_choices", "unknown_field", cancellationToken, new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = field }).ConfigureAwait(false);
            }
        }

        EnsureUnrelated(records, merged);
        var count = await references.CountReferencesAsync(adapter.RecordType, adapter.ReferenceSuffixes, duplicateIds, tenant.TenantId!.Value, cancellationToken).ConfigureAwait(false);
        if (count > 0 && UnusedOnly.Contains(entity.Key, StringComparer.Ordinal))
        {
            throw BulkTexts.Conflict("merge_referenced", count);
        }

        List<BulkRecord> duplicates = [.. duplicateIds.Select(i => byId[i])];
        var changes = Changes(entity, survivor, duplicates, input.FieldChoices);
        if (input.DryRun)
        {
            var fields = changes.Select(c => new BulkMergeFieldDto(c.Key, survivor.Values.GetValueOrDefault(c.Key), c.Value)).ToList();
            return new BulkMergeResult(Operation: null, new BulkMergePreviewDto(survivorId, duplicateIds, fields, count));
        }

        try
        {
            var operation = await ApplyAsync(entity, survivorId, duplicates, changes, input.FieldChoices, cancellationToken).ConfigureAwait(false);
            return new BulkMergeResult(operation, Preview: null);
        }
        catch (Exception exception) when (exception is BusinessRuleViolationException or ArgumentException)
        {
            throw BulkTexts.Conflict("merge_failed");
        }
    }

    private async Task<BulkOperationDto> ApplyAsync(
        BulkEntityDefinition entity,
        Guid survivorId,
        IReadOnlyList<BulkRecord> duplicates,
        IReadOnlyDictionary<string, string?> changes,
        IReadOnlyDictionary<string, string>? choices,
        CancellationToken cancellationToken)
    {
        var adapter = adapters.For(entity.Key);
        List<Guid> ids = [.. duplicates.Select(d => d.Id)];
        var operation = new BulkOperation
        {
            UserId = currentUser.UserId,
            Type = BulkOperationTypes.Merge,
            EntityType = entity.Key,
            Status = BulkOperationStatuses.Completed,
            TotalRows = ids.Count,
            ProcessedRows = ids.Count,
            SuccessRows = ids.Count,
            StartedAt = DateTime.UtcNow,
        };
        await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);

        // The duplicates go first, so the survivor can take over one of their unique values.
        var sequence = 0;
        foreach (var duplicate in duplicates)
        {
            await adapter.RemoveAsync(duplicate.Id, cancellationToken).ConfigureAwait(false);
            await snapshots.AddAsync(
                new BulkOperationSnapshot { BulkOperationId = operation.Id, EntityType = entity.Key, RecordId = duplicate.Id, Sequence = sequence++, BeforeJson = BulkJson.Serialize(duplicate.Values) },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var change = changes.Count == 0 ? null : await adapter.UpdateAsync(entity.Key, survivorId, changes, cancellationToken).ConfigureAwait(false);
        if (change is not null)
        {
            await snapshots.AddAsync(
                new BulkOperationSnapshot { BulkOperationId = operation.Id, EntityType = entity.Key, RecordId = survivorId, Sequence = sequence, BeforeJson = BulkJson.Serialize(change.Before), AfterJson = BulkJson.Serialize(change.After) },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var repointed = await references.RepointAsync(adapter.RecordType, adapter.ReferenceSuffixes, ids, survivorId, tenant.TenantId!.Value, cancellationToken).ConfigureAwait(false);
        operation.MetadataJson = BulkJson.Serialize(new BulkOperationMetadata
        {
            Merge = new BulkMergeInfo(survivorId, ids, choices, repointed),
            Scope = guard.Capture(entity.Key),
        });
        operation.CompletedAt = DateTime.UtcNow;
        operation.Version++;
        operations.Update(operation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }
}
