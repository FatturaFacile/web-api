// <copyright file="ExportWorkflowSlaReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>Handles <see cref="ExportWorkflowSlaReportQuery"/>: a workbook with three sheets, or a printable table.</summary>
/// <param name="builder">The report builder.</param>
/// <param name="translator">The translator.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class ExportWorkflowSlaReportQueryHandler(WorkflowSlaReportBuilder builder, ITranslator translator, ITabularPdfRenderer pdf)
    : IRequestHandler<ExportWorkflowSlaReportQuery, WorkflowFileDto>
{
    private const string XlsxType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <inheritdoc/>
    public Task<WorkflowFileDto> Handle(ExportWorkflowSlaReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Sheet(string name) => name.Length > 31 ? name[..31] : name;

    private static string Number(decimal? value) => value?.ToString("0.00", CultureInfo.InvariantCulture) ?? "-";

    private async Task<WorkflowFileDto> HandleCoreAsync(ExportWorkflowSlaReportQuery request, CancellationToken cancellationToken)
    {
        var report = await builder.BuildAsync(request.From, request.To, cancellationToken).ConfigureAwait(false);
        var name = string.Create(
            CultureInfo.InvariantCulture,
            $"workflow-sla-{report.Period.From:yyyy-MM-dd}-{report.Period.To:yyyy-MM-dd}.{request.Format}");
        var t = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, fallback) in new (string, string)[]
        {
            ("title", "Approval service levels"), ("by_definition", "By workflow"), ("by_node", "By step"), ("by_approver", "By approver"),
            ("definition", "Workflow"), ("node", "Step"), ("approver", "Approver"), ("steps", "Steps"), ("on_time", "On time"), ("late", "Late"),
            ("timed_out", "Timed out"), ("overdue", "Overdue"), ("open", "Open"), ("escalated", "Escalated"), ("avg_hours", "Average hours"),
        })
        {
            t[key] = await translator.TranslateAsync("workflowApi.export." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
        }

        string[] headers = [t["definition"], t["steps"], t["on_time"], t["late"], t["timed_out"], t["overdue"], t["escalated"], t["avg_hours"]];
        if (string.Equals(request.Format, "pdf", StringComparison.Ordinal))
        {
            var table = report.ByDefinition
                .Select<WorkflowSlaDefinitionDto, IReadOnlyList<string>>(r =>
                [
                    r.DefinitionName, r.Steps.ToString(CultureInfo.InvariantCulture), r.DecidedOnTime.ToString(CultureInfo.InvariantCulture),
                    r.DecidedLate.ToString(CultureInfo.InvariantCulture), r.TimedOut.ToString(CultureInfo.InvariantCulture),
                    r.PendingOverdue.ToString(CultureInfo.InvariantCulture), r.Escalated.ToString(CultureInfo.InvariantCulture), Number(r.AvgHoursToDecide),
                ])
                .ToList();
            var period = string.Create(CultureInfo.InvariantCulture, $"{report.Period.From:yyyy-MM-dd} - {report.Period.To:yyyy-MM-dd}");
            List<string> footer =
            [
                t["by_node"] + ":",
                .. report.ByNode.Select(n => string.Create(
                    CultureInfo.InvariantCulture,
                    $"{n.NodeName}: {t["steps"]} {n.Steps}, {t["overdue"]} {n.Overdue}, {t["avg_hours"]} {Number(n.AvgHoursToDecide)}")),
            ];
            var document = new TabularPdfDocument(t["title"], period, headers, table, footer);
            return new WorkflowFileDto(name, "application/pdf", await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false));
        }

        var byDefinition = report.ByDefinition
            .Select<WorkflowSlaDefinitionDto, IReadOnlyList<object?>>(r =>
            [
                LedgerAccountsExporter.Neutralize(r.DefinitionName), r.Steps, r.DecidedOnTime, r.DecidedLate, r.TimedOut, r.PendingOverdue,
                r.Escalated, r.AvgHoursToDecide,
            ])
            .ToList();
        var byNode = report.ByNode
            .Select(n => (IReadOnlyList<object?>)[LedgerAccountsExporter.Neutralize(n.NodeName), n.Steps, n.Open, n.Overdue, n.AvgHoursToDecide])
            .ToList();
        var byApprover = report.ByApprover
            .Select(a => (IReadOnlyList<object?>)[LedgerAccountsExporter.Neutralize(a.ApproverName), a.Steps, a.Open, a.Overdue, a.AvgHoursToDecide])
            .ToList();
        var workbook = new XlsxWorkbookWriter()
            .AddSheet(Sheet(t["by_definition"]), headers, byDefinition)
            .AddSheet(Sheet(t["by_node"]), [t["node"], t["steps"], t["open"], t["overdue"], t["avg_hours"]], byNode)
            .AddSheet(Sheet(t["by_approver"]), [t["approver"], t["steps"], t["open"], t["overdue"], t["avg_hours"]], byApprover)
            .ToArray();
        return new WorkflowFileDto(name, XlsxType, workbook);
    }
}
