// <copyright file="AuditLogExportRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// The columns and the cells of the export of the register: counts, hashes and codes, no free text beyond the hashes.
/// </summary>
public static class AuditLogExportRows
{
    private const char Delimiter = ',';
    private const char Enclosure = '"';
    private const char Escape = '\\';

    private static readonly char[] FormulaTriggers = ['=', '+', '-', '@', '\t', '\r'];

    private static readonly char[] EnclosureTriggers = [Delimiter, Enclosure, Escape, '\n', '\r', '\t', ' '];

    /// <summary>Gets the columns of the export, in order.</summary>
    public static IReadOnlyList<string> Columns { get; } =
    [
        "chain_sequence", "created_at", "correlation_id", "user_id", "feature_code", "data_sensitivity_class", "action_category", "provider_used", "model_used",
        "region_code", "is_sovereign_route", "pii_entities_detected_count", "status", "requires_hitl", "hitl_status", "hitl_reviewed_by", "hitl_reviewed_at",
        "latency_ms", "previous_hash", "payload_hash",
    ];

    /// <summary>Gets the cells of a record, in the order of <see cref="Columns"/>.</summary>
    /// <param name="log">The record.</param>
    /// <returns>The cells, neutralised against spreadsheet formulas.</returns>
    public static IReadOnlyList<string> Cells(AiAuditLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return
        [
            Safe(log.ChainSequence.ToString(CultureInfo.InvariantCulture)),
            Safe(Moment(log.CreatedAt)),
            Safe(log.CorrelationId),
            Safe(log.UserId?.ToString("D") ?? string.Empty),
            Safe(log.FeatureCode),
            Safe(log.DataSensitivityClass),
            Safe(log.ActionCategory),
            Safe(log.ProviderUsed ?? string.Empty),
            Safe(log.ModelUsed ?? string.Empty),
            Safe(log.RegionCode ?? string.Empty),
            Flag(log.IsSovereignRoute),
            Safe(log.PiiEntitiesDetectedCount.ToString(CultureInfo.InvariantCulture)),
            Safe(log.Status),
            Flag(log.RequiresHitl),
            Safe(log.HitlStatus),
            Safe(log.HitlReviewedBy?.ToString("D") ?? string.Empty),
            Safe(log.HitlReviewedAt is { } at ? Moment(at) : string.Empty),
            Safe(log.LatencyMs.ToString(CultureInfo.InvariantCulture)),
            Safe(log.PreviousHash),
            Safe(log.PayloadHash),
        ];
    }

    /// <summary>Neutralises a cell that a spreadsheet would run as a formula.</summary>
    /// <param name="value">The cell.</param>
    /// <returns>The cell, prefixed with an apostrophe when it starts like a formula.</returns>
    public static string Safe(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length > 0 && FormulaTriggers.Contains(value[0]) ? "'" + value : value;
    }

    /// <summary>Writes the rows as a CSV file (comma, double quote, escape character backslash, like PHP "fputcsv").</summary>
    /// <param name="rows">The rows, the header first.</param>
    /// <returns>The UTF-8 bytes.</returns>
    public static byte[] ToCsv(IEnumerable<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        foreach (var row in rows)
        {
            text.AppendJoin(Delimiter, row.Select(Field));
            _ = text.Append('\n');
        }

        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private static string Flag(bool value) => value ? "1" : "0";

    private static string Moment(DateTime at) => at.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", CultureInfo.InvariantCulture);

    private static string Field(string value)
    {
        if (value.IndexOfAny(EnclosureTriggers) < 0)
        {
            return value;
        }

        var field = new StringBuilder().Append(Enclosure);
        var escaped = false;
        foreach (var character in value)
        {
            if (character == Escape)
            {
                escaped = true;
            }
            else if (!escaped && character == Enclosure)
            {
                _ = field.Append(Enclosure);
            }
            else
            {
                escaped = false;
            }

            _ = field.Append(character);
        }

        return field.Append(Enclosure).ToString();
    }
}
