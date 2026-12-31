// <copyright file="CompliancePackageBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Siem;

/// <summary>Assembles the inspection package of the administrator access log and signs its manifest with HMAC-SHA256.</summary>
/// <param name="logs">The access audit log.</param>
/// <param name="journal">The personal data journal.</param>
/// <param name="executor">The query executor.</param>
/// <param name="verifier">The chain verifier.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class CompliancePackageBuilder(
    IRepository<UserAccessLog> logs,
    IRepository<PersonalDataAccessLog> journal,
    IQueryExecutor executor,
    SiemChainVerifier verifier,
    IDateTimeProvider clock,
    IOptions<SiemOptions> options)
{
    private static readonly byte[] ProcessKey = RandomNumberGenerator.GetBytes(32);

    private static readonly string[] CsvColumns =
    [
        "chain_sequence", "occurred_at", "event_type", "anomaly", "user_id", "email_attempted", "ip_address", "geo_country_code", "geo_city",
        "client_platform", "is_sysadmin_action", "immutable_hash",
    ];

    /// <summary>Builds the package.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package.</returns>
    public Task<CompliancePackageDto> BuildAsync(Guid tenantId, ExportComplianceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return BuildCoreAsync(tenantId, request, cancellationToken);
    }

    private static int WholeMonths(DateTime from, DateTime to)
    {
        var months = ((to.Year - from.Year) * 12) + to.Month - from.Month;
        return Math.Max(0, from.AddMonths(months) > to ? months - 1 : months);
    }

    private static SortedDictionary<string, object?> Row(ChainedRecord record)
    {
        var row = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["id"] = record.Id,
            ["tenant_id"] = record.TenantId,
            ["chain_sequence"] = record.ChainSequence,
            ["occurred_at"] = ChainedRecord.Instant(record.OccurredAt),
            ["previous_hash"] = record.PreviousHash,
            ["immutable_hash"] = record.ImmutableHash,
        };
        record.AddPayload(row);
        return row;
    }

    private static string Csv(IReadOnlyList<SortedDictionary<string, object?>> rows)
    {
        var text = new StringBuilder().AppendJoin(',', CsvColumns).Append("\r\n");
        foreach (var row in rows)
        {
            _ = text.AppendJoin(',', CsvColumns.Select(c => Cell(row.GetValueOrDefault(c)))).Append("\r\n");
        }

        return text.ToString();
    }

    private static string Cell(object? value)
    {
        var text = Convert.ToString(value is bool flag ? Convert.ToInt32(flag) : value, CultureInfo.InvariantCulture) ?? string.Empty;

        // A spreadsheet must not evaluate an attacker controlled cell.
        if (text.Length > 0 && "=+-@\t\r".Contains(text[0], StringComparison.Ordinal))
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }

    private static string Report(ComplianceRegime regime, Guid tenantId, DateTime now, (int Access, int Journal) counts, IReadOnlyDictionary<string, ChainStatusDto> chains, int months)
    {
        var rows = string.Concat(chains.Select(c => string.Create(
            CultureInfo.InvariantCulture,
            $"<tr><td>{c.Key}</td><td>{c.Value.Status}</td><td>{c.Value.Checked}</td><td><code>{c.Value.HeadHash}</code></td></tr>")));
        var satisfied = months >= regime.MinimumRetentionMonths ? "satisfied" : "not yet satisfied";
        return string.Create(
            CultureInfo.InvariantCulture,
            $"<!doctype html><html><head><meta charset=\"utf-8\"><title>SIEM audit report</title></head><body><h1>{WebUtility.HtmlEncode(regime.Regulation)}</h1><p>Tenant: {tenantId} - Jurisdiction: {regime.Jurisdiction} - Generated: {ChainedRecord.Instant(now)}</p><p>Access log records: {counts.Access} - Personal data journal records: {counts.Journal}</p><p>Retention: {months} of {regime.MinimumRetentionMonths} required months ({satisfied})</p><table border=\"1\" cellpadding=\"4\"><tr><th>Chain</th><th>Status</th><th>Records</th><th>Head hash (SHA-256)</th></tr>{rows}</table><p>Chain rule: immutable_hash = SHA256(previous_hash + canonical payload). The signed manifest lists the SHA-256 of every file.</p></body></html>");
    }

    private async Task<CompliancePackageDto> BuildCoreAsync(Guid tenantId, ExportComplianceCommand request, CancellationToken cancellationToken)
    {
        var regime = ComplianceRegimes.For(request.Jurisdiction!);
        var from = SiemDates.Parse(request.From, endOfDay: false);
        var to = SiemDates.Parse(request.To, endOfDay: true);
        var access = await AccessRowsAsync(request.AdministratorAccessOnly ?? true, from, to, cancellationToken).ConfigureAwait(false);
        var accessChain = await verifier.VerifyAsync<UserAccessLog>(tenantId, cancellationToken).ConfigureAwait(false);
        var files = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["access-log.json"] = JsonSerializer.Serialize(access),
            ["access-log.csv"] = Csv(access),
        };
        var chains = new Dictionary<string, ChainStatusDto>(StringComparer.Ordinal) { ["access_log"] = accessChain };
        var journalCount = 0;
        if (regime.CoversPersonalDataJournal)
        {
            var rows = await JournalRowsAsync(from, to, cancellationToken).ConfigureAwait(false);
            journalCount = rows.Count;
            files["personal-data-journal.json"] = JsonSerializer.Serialize(rows);
            chains["personal_data_journal"] = await verifier.VerifyAsync<PersonalDataAccessLog>(tenantId, cancellationToken).ConfigureAwait(false);
        }

        files["chain-verification.json"] = JsonSerializer.Serialize(chains);
        var now = clock.UtcNow;
        var first = await executor.ToListAsync(logs.Query().OrderBy(l => l.ChainSequence).Take(1), cancellationToken).ConfigureAwait(false);
        var months = first.Count == 0 ? 0 : WholeMonths(first[0].OccurredAt, now);
        var retention = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["required_months"] = regime.MinimumRetentionMonths,
            ["covered_months"] = months,
            ["satisfied"] = months >= regime.MinimumRetentionMonths,
        };
        files["report.html"] = Report(regime, tenantId, now, (access.Count, journalCount), chains, months);

        var manifest = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["generator"] = "FatturaFacile SIEM",
            ["jurisdiction"] = regime.Jurisdiction,
            ["regulation"] = regime.Regulation,
            ["tenant_id"] = tenantId,
            ["generated_at"] = ChainedRecord.Instant(now),
            ["range"] = new SortedDictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to },
            ["record_counts"] = new SortedDictionary<string, object?>(StringComparer.Ordinal) { ["access_log"] = access.Count, ["personal_data_journal"] = journalCount },
            ["chain"] = new SortedDictionary<string, object?>(StringComparer.Ordinal)
            {
                ["access_log_head_hash"] = accessChain.HeadHash,
                ["access_log_status"] = accessChain.Status,
                ["access_log_records"] = accessChain.Checked,
            },
            ["retention"] = retention,
            ["files"] = files.ToDictionary(
                f => f.Key,
                f => new SortedDictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["sha256"] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(f.Value))),
                    ["bytes"] = Encoding.UTF8.GetByteCount(f.Value),
                },
                StringComparer.Ordinal),
        };
        manifest["signature"] = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["algorithm"] = "HMAC-SHA256",
            ["value"] = Sign(JsonSerializer.Serialize(manifest)),
        };
        var name = string.Create(CultureInfo.InvariantCulture, $"siem-{regime.Jurisdiction.ToLowerInvariant()}-access-log-{now:yyyyMMdd-HHmmss}.json");
        return new CompliancePackageDto(name, regime.Jurisdiction, regime.Regulation, JsonSerializer.SerializeToElement(manifest), files);
    }

    private async Task<List<SortedDictionary<string, object?>>> AccessRowsAsync(bool administratorsOnly, DateTime? from, DateTime? to, CancellationToken cancellationToken)
    {
        var rows = logs.Query();
        if (administratorsOnly)
        {
            rows = rows.Where(l => l.IsSysadminAction || l.EventType == AccessEventTypes.ImpossibleTravelAlert);
        }

        if (from is { } start)
        {
            rows = rows.Where(l => l.OccurredAt >= start);
        }

        if (to is { } end)
        {
            rows = rows.Where(l => l.OccurredAt <= end);
        }

        var page = await executor.ToListAsync(rows.OrderBy(l => l.ChainSequence).Take(options.Value.ExportMaxRows), cancellationToken).ConfigureAwait(false);
        return [.. page.Select(Row)];
    }

    private async Task<List<SortedDictionary<string, object?>>> JournalRowsAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken)
    {
        var rows = journal.Query();
        if (from is { } start)
        {
            rows = rows.Where(l => l.OccurredAt >= start);
        }

        if (to is { } end)
        {
            rows = rows.Where(l => l.OccurredAt <= end);
        }

        var page = await executor.ToListAsync(rows.OrderBy(l => l.ChainSequence).Take(options.Value.ExportMaxRows), cancellationToken).ConfigureAwait(false);
        return [.. page.Select(Row)];
    }

    private string Sign(string text)
    {
        var key = string.IsNullOrWhiteSpace(options.Value.SigningKey) ? ProcessKey : Encoding.UTF8.GetBytes(options.Value.SigningKey);
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(text)));
    }
}
