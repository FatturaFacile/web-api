// <copyright file="EightDRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>When a discipline has the data needed to be left.</summary>
public static class EightDRules
{
    /// <summary>Tells whether a discipline is complete.</summary>
    /// <param name="report">The report.</param>
    /// <param name="actions">Its actions.</param>
    /// <param name="discipline">The discipline.</param>
    /// <returns>True when it is complete.</returns>
    public static bool IsComplete(QmcEightDReport report, IReadOnlyList<QmcEightDAction> actions, int discipline)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(actions);
        var live = actions.Where(x => !string.Equals(x.Status, QmcVocabulary.Cancelled, StringComparison.Ordinal)).ToList();
        return discipline switch
        {
            1 => report.LeaderId is not null && Filled(report.Team, "leader_id"),
            2 => Filled(report.Problem, "what") && Filled(report.Problem, "how_many"),
            3 => Items(report.Containment, "actions") > 0 || live.Exists(x => x.Discipline == 3 && string.Equals(x.Type, "containment", StringComparison.Ordinal)),
            4 => Items(report.RootCause, "why_chain") > 0 && Filled(report.RootCause, "escape_point"),
            5 => live.Exists(x => x.Discipline == 5 && string.Equals(x.Type, "corrective", StringComparison.Ordinal)),
            6 => CorrectiveActionsDone(live),
            7 => Items(report.Prevention, "items") > 0,
            _ => true,
        };
    }

    private static bool CorrectiveActionsDone(List<QmcEightDAction> live)
    {
        var corrective = live.Where(x => string.Equals(x.Type, "corrective", StringComparison.Ordinal)).ToList();
        return corrective.Count > 0 && corrective.TrueForAll(x => string.Equals(x.Status, "done", StringComparison.Ordinal)
            && (!string.IsNullOrWhiteSpace(x.EvidenceNotes) || x.EvidenceDocumentId is not null));
    }

    private static JsonElement? Member(string? json, string name) =>
        json is not null && JsonSerializer.Deserialize<JsonElement>(json).TryGetProperty(name, out var value) ? value : null;

    private static bool Filled(string? json, string name) =>
        Member(json, name) is { ValueKind: JsonValueKind.String } value && !string.IsNullOrWhiteSpace(value.GetString());

    private static int Items(string? json, string name) =>
        Member(json, name) is { ValueKind: JsonValueKind.Array } value ? value.GetArrayLength() : 0;
}
