// <copyright file="AuditBulkDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="AuditBulkDataQuery"/>.</summary>
/// <param name="adapters">The record sources.</param>
/// <param name="rules">The quality rules.</param>
public sealed class AuditBulkDataQueryHandler(BulkRecordAdapters adapters, BulkQualityRules rules) : IRequestHandler<AuditBulkDataQuery, BulkAuditDto>
{
    private const int MaxScan = 100000;

    private const int SampleIds = 5;

    private const string Orphan = "orphan_reference";

    /// <inheritdoc/>
    public Task<BulkAuditDto> Handle(AuditBulkDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Collect(Dictionary<string, (string Severity, HashSet<Guid> Ids)> found, string code, string severity, Guid id)
    {
        if (!found.TryGetValue(code, out var issue))
        {
            found[code] = issue = (severity, []);
        }

        _ = issue.Ids.Add(id);
    }

    private static void CheckValues(
        BulkEntityDefinition entity,
        BulkQualityRuleSet set,
        IReadOnlyList<BulkRecord> records,
        Dictionary<string, (string Severity, HashSet<Guid> Ids)> found)
    {
        var fields = entity.Fields.Where(f => f.LookupEntity is null).ToArray();
        var headers = fields.Select(f => f.Name).ToArray();
        var processor = new BulkRowProcessor(
            entity,
            headers,
            headers.ToDictionary(h => h, h => (string?)h, StringComparer.Ordinal),
            normalizers: null,
            new Dictionary<string, IReadOnlyDictionary<string, Guid>>(StringComparer.Ordinal),
            set);
        var number = 0;
        foreach (var record in records)
        {
            var row = processor.Process(++number, [.. fields.Select(f => record.Values.GetValueOrDefault(f.Column) ?? string.Empty)]);

            // The presence rules of a file do not apply to a stored record.
            foreach (var issue in row.Issues.Where(i => i.Code is not ("required" or "missing_identity")))
            {
                Collect(found, issue.Code, issue.Severity, record.Id);
            }
        }
    }

    private async Task CheckReferencesAsync(
        BulkEntityDefinition entity,
        BulkQualityRuleSet set,
        IReadOnlyList<BulkRecord> records,
        Dictionary<string, (string Severity, HashSet<Guid> Ids)> found,
        CancellationToken cancellationToken)
    {
        if (!set.IsEnabled(BulkQualityRuleSet.Integrity, Orphan))
        {
            return;
        }

        foreach (var field in entity.Fields.Where(f => f.LookupEntity is not null))
        {
            var existing = await adapters.For(field.LookupEntity!).LabelsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var record in records)
            {
                if (Guid.TryParse(record.Values.GetValueOrDefault(field.Column), out var id) && !existing.ContainsKey(id))
                {
                    Collect(found, Orphan, set.Severity(Orphan), record.Id);
                }
            }
        }
    }

    private async Task<BulkAuditDto> HandleCoreAsync(AuditBulkDataQuery request, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(request.Entity)!;
        var set = await rules.ForAsync(entity, cancellationToken).ConfigureAwait(false);
        var all = await adapters.Source(entity.Key).ListAsync(entity.Key, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<BulkRecord> records = [.. all.Take(MaxScan)];
        var found = new Dictionary<string, (string Severity, HashSet<Guid> Ids)>(StringComparer.Ordinal);
        CheckValues(entity, set, records, found);
        await CheckReferencesAsync(entity, set, records, found, cancellationToken).ConfigureAwait(false);

        var duplicates = new List<BulkDuplicateKeyCountDto>();
        foreach (var key in entity.DedupeKeys.Keys.Where(k => set.IsEnabled(BulkQualityRuleSet.Deduplication, "dedupe_" + k)))
        {
            var groups = BulkDuplicateGroups.Find(entity, key, records);
            duplicates.Add(new BulkDuplicateKeyCountDto(key, groups.Count, groups.Sum(g => g.Records.Count)));
        }

        var flagged = found.Values.Where(i => !string.Equals(i.Severity, BulkQualityRuleSet.Info, StringComparison.Ordinal))
            .SelectMany(i => i.Ids).Distinct().Count();
        var affected = Math.Min(records.Count, flagged + duplicates.Sum(d => d.Records));
        var score = records.Count == 0 ? 100m : Math.Round(100m * (records.Count - affected) / records.Count, 1, MidpointRounding.ToEven);
        var issues = found.Select(p => new BulkAuditIssueDto(p.Key, p.Value.Severity, p.Value.Ids.Count, [.. p.Value.Ids.Take(SampleIds)]))
            .OrderByDescending(i => i.AffectedCount)
            .ThenBy(i => i.RuleCode, StringComparer.Ordinal)
            .ToList();
        return new BulkAuditDto(entity.Key, all.Count, records.Count, score, issues, duplicates);
    }
}
