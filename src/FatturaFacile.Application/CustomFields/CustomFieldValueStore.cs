// <copyright file="CustomFieldValueStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads and writes the values of the records of the current company.</summary>
/// <param name="values">The values.</param>
public sealed class CustomFieldValueStore(IRepository<CustomFieldValue> values)
{
    private static readonly IReadOnlyDictionary<string, object?> Nothing = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Reads the values of records.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="recordIds">The records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A function answering the values of one record by key.</returns>
    public Task<Func<Guid, IReadOnlyDictionary<string, object?>>> LoadAsync(
        string entity,
        IReadOnlyList<Guid> recordIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recordIds);
        return LoadCoreAsync(entity, recordIds, cancellationToken);
    }

    /// <summary>Replaces the values of a record; the caller saves the unit of work.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="record">Every value of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReplaceAsync(string entity, Guid recordId, IReadOnlyDictionary<string, object?> record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ReplaceCoreAsync(entity, recordId, record, cancellationToken);
    }

    private static object? Read(string json) => CustomFieldScalars.FromJson(CustomFieldJson.Parse(json)!.Value);

    private static void Fill(CustomFieldValue row, object? value, string json)
    {
        row.ValueJson = json;
        row.TextValue = value is IReadOnlyList<object?> list
            ? "\n" + string.Join('\n', list.Select(CustomFieldScalars.Text)) + "\n"
            : CustomFieldScalars.Text(value);
        row.NumberValue = value switch
        {
            bool flag => flag ? 1d : 0d,
            _ => CustomFieldScalars.TryNumber(value, out var number) ? number : null,
        };
    }

    private async Task<Func<Guid, IReadOnlyDictionary<string, object?>>> LoadCoreAsync(
        string entity,
        IReadOnlyList<Guid> recordIds,
        CancellationToken cancellationToken)
    {
        var wanted = recordIds.ToList();
        var rows = wanted.Count == 0
            ? []
            : await values.ListAsync(v => v.EntityType == entity && wanted.Contains(v.RecordId), cancellationToken).ConfigureAwait(false);
        var byRecord = rows.GroupBy(v => v.RecordId).ToDictionary(
            g => g.Key,
            g => (IReadOnlyDictionary<string, object?>)g.ToDictionary(v => v.FieldKey, v => Read(v.ValueJson), StringComparer.Ordinal));
        return id => byRecord.GetValueOrDefault(id, Nothing);
    }

    private async Task ReplaceCoreAsync(string entity, Guid recordId, IReadOnlyDictionary<string, object?> record, CancellationToken cancellationToken)
    {
        var rows = (await values.ListAsync(v => v.EntityType == entity && v.RecordId == recordId, cancellationToken).ConfigureAwait(false))
            .ToDictionary(v => v.FieldKey, StringComparer.Ordinal);
        foreach (var (key, value) in record)
        {
            var json = JsonSerializer.Serialize(value);
            var row = rows.GetValueOrDefault(key);
            if (row is null)
            {
                row = new CustomFieldValue { EntityType = entity, RecordId = recordId, FieldKey = key };
                Fill(row, value, json);
                await values.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
            else if (!string.Equals(row.ValueJson, json, StringComparison.Ordinal))
            {
                Fill(row, value, json);
                values.Update(row);
            }
        }

        foreach (var row in rows.Values.Where(r => !record.ContainsKey(r.FieldKey)))
        {
            values.Remove(row);
        }
    }
}
