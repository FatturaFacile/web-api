// <copyright file="ListBulkDuplicateGroupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="ListBulkDuplicateGroupsQuery"/>.</summary>
/// <param name="adapters">The record sources.</param>
/// <param name="texts">The texts.</param>
public sealed class ListBulkDuplicateGroupsQueryHandler(BulkRecordAdapters adapters, BulkTexts texts) : IRequestHandler<ListBulkDuplicateGroupsQuery, GridPagedResult<BulkDuplicateGroupDto>>
{
    private const int GroupRecordLimit = 10;

    /// <inheritdoc/>
    public Task<GridPagedResult<BulkDuplicateGroupDto>> Handle(ListBulkDuplicateGroupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<BulkDuplicateGroupDto>> HandleCoreAsync(ListBulkDuplicateGroupsQuery request, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(request.Entity)!;
        if (request.Key is not { } key || !entity.DedupeKeys.ContainsKey(key))
        {
            throw await texts.RejectionAsync("key", "unknown_dedupe_key", cancellationToken).ConfigureAwait(false);
        }

        var records = await adapters.Source(entity.Key).ListAsync(entity.Key, cancellationToken).ConfigureAwait(false);
        var groups = BulkDuplicateGroups.Find(entity, key, records);
        var labels = new Dictionary<string, IReadOnlyDictionary<Guid, string>>(StringComparer.Ordinal);
        foreach (var source in entity.Fields.Select(f => f.LookupEntity).Where(e => e is not null).Select(e => e!).Distinct(StringComparer.Ordinal))
        {
            labels[source] = await adapters.For(source).LabelsAsync(cancellationToken).ConfigureAwait(false);
        }

        IReadOnlyDictionary<string, string?> Present(BulkRecord record)
        {
            var values = new Dictionary<string, string?>(StringComparer.Ordinal) { ["id"] = record.Id.ToString("D") };
            foreach (var field in entity.Fields)
            {
                var value = record.Values.GetValueOrDefault(field.Column);
                values[field.Name] = field.LookupEntity is { } source && Guid.TryParse(value, out var id) ? labels[source].GetValueOrDefault(id) : value;
            }

            values["updated_at"] = record.UpdatedAt?.ToString("O", CultureInfo.InvariantCulture);
            return values;
        }

        var skip = (int)Math.Min(int.MaxValue, (request.Page - 1L) * request.PerPage);
        var items = groups.Skip(skip).Take(request.PerPage)
            .Select(g => new BulkDuplicateGroupDto(key, g.Value, [.. g.Records.Take(GroupRecordLimit).Select(Present)]))
            .ToList();
        return new GridPagedResult<BulkDuplicateGroupDto>(items, groups.Count, request.Page, request.PerPage);
    }
}
