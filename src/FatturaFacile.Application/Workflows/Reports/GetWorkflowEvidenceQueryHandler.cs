// <copyright file="GetWorkflowEvidenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>
/// Handles <see cref="GetWorkflowEvidenceQuery"/>: date, time, identity, channel and reason of every step, as internal
/// control evidence. It calculates and asserts no tax. Who may read the audit trail may read it.
/// </summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="definitions">The definitions, deleted ones included.</param>
/// <param name="entries">The audit entries.</param>
/// <param name="trail">The chain rules.</param>
/// <param name="people">The members.</param>
/// <param name="subjects">The documents.</param>
/// <param name="sender">The sender, for the timeline.</param>
/// <param name="translator">The translator.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class GetWorkflowEvidenceQueryHandler(
    WorkflowVisibility visibility,
    IWorkflowDefinitionHistory definitions,
    IRepository<WorkflowAuditEntry> entries,
    Engine.WorkflowAuditTrail trail,
    IWorkflowPeopleDirectory people,
    IWorkflowSubjectDirectory subjects,
    ISender sender,
    ITranslator translator,
    ITabularPdfRenderer pdf)
    : IRequestHandler<GetWorkflowEvidenceQuery, WorkflowFileDto>
{
    /// <inheritdoc/>
    public Task<WorkflowFileDto> Handle(GetWorkflowEvidenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Moment(DateTime? value, string format) => value?.ToString(format, CultureInfo.InvariantCulture) ?? "-";

    private async Task<WorkflowFileDto> HandleCoreAsync(GetWorkflowEvidenceQuery request, CancellationToken cancellationToken)
    {
        var instance = await visibility.RequireAuditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = instance.Id;
        var t = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, fallback) in new (string, string)[]
        {
            ("title", "Approval evidence"), ("document", "Document"), ("requester", "Requester"), ("amount", "Amount"), ("workflow", "Workflow"),
            ("status", "Status"), ("started", "Started"), ("completed", "Completed"), ("date", "Date"), ("time", "Time (UTC)"), ("identity", "Identity"),
            ("node", "Step"), ("outcome", "Outcome"), ("channel", "Channel"), ("reason", "Reason"), ("chain_intact", "Audit chain intact, entries:"),
            ("chain_broken", "Audit chain BROKEN, entries:"), ("neutrality", "Internal control evidence. It does not calculate or assert any tax."),
        })
        {
            t[key] = await translator.TranslateAsync("workflowApi.evidence." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
        }

        WorkflowSubjectFacts? facts = null;
        if (subjects.Handles(instance.ApprovableType))
        {
            var found = await subjects.LookupAsync(instance.ApprovableType, [instance.ApprovableId], cancellationToken).ConfigureAwait(false);
            facts = found.GetValueOrDefault(instance.ApprovableId);
        }

        var definition = (await definitions.ListIncludingDeletedAsync([instance.WorkflowDefinitionId], cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();
        var names = await people.NamesAsync([instance.InitiatorUserId], cancellationToken).ConfigureAwait(false);
        var chain = await entries.ListAsync(e => e.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        var verification = trail.Verify(instance, chain);
        var timeline = await sender.Send(new GetWorkflowTimelineQuery(id), cancellationToken).ConfigureAwait(false);

        var rows = timeline
            .Select<WorkflowTimelineEntryDto, IReadOnlyList<string>>(e =>
            [
                Moment(e.DecidedAt, "yyyy-MM-dd"), Moment(e.DecidedAt, "HH:mm:ss"), e.Actor ?? "-", e.NodeName ?? string.Empty, e.Status,
                e.Channel ?? string.Empty, e.Comment ?? string.Empty,
            ])
            .ToList();
        var amount = facts?.Amount is { } value
            ? string.Create(CultureInfo.InvariantCulture, $"{value:N2} {facts.Currency}").TrimEnd()
            : "-";
        List<string> footer =
        [
            $"{t["requester"]}: {names.GetValueOrDefault(instance.InitiatorUserId) ?? "-"}",
            $"{t["amount"]}: {amount}",
            string.Create(CultureInfo.InvariantCulture, $"{t["workflow"]}: {definition?.Name} v{instance.WorkflowDefinitionVersion}"),
            $"{t["status"]}: {instance.Status}",
            $"{t["started"]}: {Moment(instance.StartedAt, "yyyy-MM-dd HH:mm:ss")}",
            $"{t["completed"]}: {Moment(instance.CompletedAt, "yyyy-MM-dd HH:mm:ss")}",
            string.Create(CultureInfo.InvariantCulture, $"{t[verification.IsValid ? "chain_intact" : "chain_broken"]} {chain.Count}"),
            t["neutrality"],
        ];
        var subtitle = $"{t["document"]}: {facts?.Label ?? instance.ApprovableId.ToString()} ({instance.ApprovableType})";
        string[] headers = [t["date"], t["time"], t["identity"], t["node"], t["outcome"], t["channel"], t["reason"]];
        var bytes = await pdf.RenderAsync(new TabularPdfDocument(t["title"], subtitle, headers, rows, footer), 1, cancellationToken).ConfigureAwait(false);
        return new WorkflowFileDto($"approval-evidence-{instance.ApprovableId}.pdf", "application/pdf", bytes);
    }
}
