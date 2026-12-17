// <copyright file="NonconformityReportRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Renders the printable report with the containment, the actions and the history, in the language of the caller.</summary>
/// <param name="translator">The translator.</param>
public sealed class NonconformityReportRenderer(ITranslator translator)
{
    private const string Group = "quality";
    private const string DateFormat = "yyyy-MM-dd";

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["report.number"] = "Number",
        ["report.source"] = "Source",
        ["report.severity"] = "Severity",
        ["report.priority"] = "Priority",
        ["report.status"] = "Status",
        ["report.detected_at"] = "Detected on",
        ["report.due_date"] = "Due date",
        ["report.department"] = "Department",
        ["report.lot_number"] = "Lot",
        ["report.affected_quantity"] = "Affected quantity",
        ["report.non_quality_cost"] = "Cost of non-quality",
        ["report.containment"] = "Containment",
        ["report.containment_type"] = "Containment type",
        ["report.blocked_quantity"] = "Blocked quantity",
        ["report.containment_action"] = "Immediate action",
        ["report.containment_completed_at"] = "Containment completed",
        ["report.root_cause"] = "Root cause",
        ["report.none"] = "None",
        ["report.analyses"] = "Root cause analyses",
        ["report.actions"] = "Corrective and preventive actions",
        ["report.evidence"] = "Evidence",
        ["report.timeline"] = "History",
    };

    /// <summary>Renders the report.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="actions">The actions.</param>
    /// <param name="analyses">The root cause analyses.</param>
    /// <param name="evidence">The evidence.</param>
    /// <param name="timeline">The timeline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public Task<byte[]> RenderAsync(
        QualityNonconformity record,
        IReadOnlyList<QualityCapaAction> actions,
        IReadOnlyList<QualityRootCauseAnalysis> analyses,
        IReadOnlyList<QualityEvidence> evidence,
        IReadOnlyList<NonconformityEventDto> timeline,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(actions);
        ArgumentNullException.ThrowIfNull(analyses);
        ArgumentNullException.ThrowIfNull(evidence);
        ArgumentNullException.ThrowIfNull(timeline);
        return RenderCoreAsync(record, actions, analyses, evidence, timeline, cancellationToken);
    }

    private static string? Day(DateOnly? date) => date?.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string? Number(decimal? value) => value?.ToString("0.###", CultureInfo.InvariantCulture);

    private async Task<byte[]> RenderCoreAsync(
        QualityNonconformity record,
        IReadOnlyList<QualityCapaAction> actions,
        IReadOnlyList<QualityRootCauseAnalysis> analyses,
        IReadOnlyList<QualityEvidence> evidence,
        IReadOnlyList<NonconformityEventDto> timeline,
        CancellationToken cancellationToken)
    {
        var lines = new List<string>();

        async Task<string> Label(string key) =>
            await translator.TranslateAsync($"{Group}.report.{key}", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
            ?? English.GetValueOrDefault("report." + key, key);

        async Task<string> Coded(string group, string code) =>
            await translator.TranslateAsync($"{Group}.enums.{group}.{code}", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? code;

        async Task Row(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                lines.Add($"{await Label(key).ConfigureAwait(false)}: {value}");
            }
        }

        if (!string.IsNullOrWhiteSpace(record.Description))
        {
            lines.Add(record.Description);
        }

        await Row("number", record.Number).ConfigureAwait(false);
        await Row("source", await Coded("source", record.Source).ConfigureAwait(false)).ConfigureAwait(false);
        await Row("severity", await Coded("severity", record.Severity).ConfigureAwait(false)).ConfigureAwait(false);
        await Row("priority", await Coded("priority", record.Priority).ConfigureAwait(false)).ConfigureAwait(false);
        await Row("status", await Coded("status", record.Status).ConfigureAwait(false)).ConfigureAwait(false);
        await Row("detected_at", Day(record.DetectedAt)).ConfigureAwait(false);
        await Row("due_date", Day(record.DueDate)).ConfigureAwait(false);
        await Row("department", record.Department).ConfigureAwait(false);
        await Row("lot_number", record.LotNumber).ConfigureAwait(false);
        await Row("affected_quantity", Number(record.AffectedQuantity)).ConfigureAwait(false);
        await Row("non_quality_cost", record.NonQualityCost is null ? null : $"{Number(record.NonQualityCost)} {record.CostCurrency}".TrimEnd()).ConfigureAwait(false);

        lines.Add(string.Empty);
        lines.Add(await Label("containment").ConfigureAwait(false));
        await Row("containment_type", record.ContainmentType is null ? null : await Coded("containment", record.ContainmentType).ConfigureAwait(false)).ConfigureAwait(false);
        await Row("blocked_quantity", Number(record.BlockedQuantity)).ConfigureAwait(false);
        await Row("containment_action", record.ContainmentAction).ConfigureAwait(false);
        await Row("containment_completed_at", record.ContainmentCompletedAt?.ToString(DateFormat, CultureInfo.InvariantCulture)).ConfigureAwait(false);
        await Row("root_cause", record.RootCause).ConfigureAwait(false);

        lines.Add(string.Empty);
        lines.Add(await Label("analyses").ConfigureAwait(false));
        if (analyses.Count == 0)
        {
            lines.Add(await Label("none").ConfigureAwait(false));
        }

        foreach (var analysis in analyses)
        {
            lines.Add($"{await Coded("method", analysis.Method).ConfigureAwait(false)}: {analysis.ProblemStatement}");
            lines.AddRange(RcaReportLines.Of(analysis.Content));
            await Row("root_cause", analysis.RootCause).ConfigureAwait(false);
        }

        lines.Add(string.Empty);
        lines.Add(await Label("actions").ConfigureAwait(false));
        if (actions.Count == 0)
        {
            lines.Add(await Label("none").ConfigureAwait(false));
        }

        foreach (var action in actions)
        {
            var type = await Coded("capa_type", action.Type).ConfigureAwait(false);
            var status = await Coded("capa_status", action.Status).ConfigureAwait(false);
            lines.Add($"{action.Number} | {type} | {action.Title} | {Day(action.DueDate)} | {status}");
        }

        lines.Add(string.Empty);
        lines.Add(await Label("evidence").ConfigureAwait(false));
        if (evidence.Count == 0)
        {
            lines.Add(await Label("none").ConfigureAwait(false));
        }

        foreach (var file in evidence)
        {
            lines.Add(file.Caption is null ? file.OriginalName : $"{file.OriginalName} - {file.Caption}");
        }

        lines.Add(string.Empty);
        lines.Add(await Label("timeline").ConfigureAwait(false));
        foreach (var entry in timeline)
        {
            var name = await Coded("event", entry.Event).ConfigureAwait(false);
            var move = entry.ToStatus is null ? string.Empty : $"{entry.FromStatus} -> {entry.ToStatus}".TrimStart(' ', '-', '>');
            lines.Add($"{entry.CreatedAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} | {name} | {move}");
        }

        return SimplePdfWriter.Write($"{record.Number} - {record.Title}", lines);
    }
}
