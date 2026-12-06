// <copyright file="InvoiceMatchResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The exception resolution of a blocked invoice (Laravel "InvoiceMatchResolutionService"): request a credit note from the
/// supplier, re-match against updated order and receipt data, accept some of the discrepant lines (partial resolution) or
/// override the whole block as supervisor or CFO. Every action is written to the resolution history.
/// </summary>
/// <param name="matchLines">The lines of the runs.</param>
/// <param name="resolutions">The resolutions of the runs.</param>
/// <param name="runner">The runner of one invoice.</param>
/// <param name="writer">The run writer.</param>
/// <param name="clock">The clock.</param>
public sealed class InvoiceMatchResolver(
    IRepository<InvoiceMatchLine> matchLines,
    IRepository<InvoiceMatchResolution> resolutions,
    InvoiceMatchRunner runner,
    InvoiceMatchRunWriter writer,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Asks the supplier for a credit note for the variance: the invoice stays blocked until it is re-matched or resolved.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="request">The reason, the expected credit and who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run after the action.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The run does not block the invoice.</exception>
    public Task<InvoiceMatchingRun> RequestCreditNoteAsync(InvoiceMatchingRun run, ResolutionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(request);
        return RequestCreditNoteCoreAsync(run, request, cancellationToken);
    }

    /// <summary>
    /// Evaluates the invoice again with the current order and receipt data (a goods receipt booked late, a corrected order
    /// price). The new run becomes the current one.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="reason">The reason given, if any.</param>
    /// <param name="actorId">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new current run.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The run does not block the invoice.</exception>
    public Task<InvoiceMatchingRun> RematchAsync(InvoiceMatchingRun run, string? reason, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return RematchCoreAsync(run, reason, actorId, cancellationToken);
    }

    /// <summary>
    /// Accepts the named discrepant lines. When no discrepant line is left the invoice is released (status resolved).
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="lineIds">The lines to accept.</param>
    /// <param name="request">The reason and who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run after the action.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The run does not block the invoice or a line is not a discrepancy of it.</exception>
    public Task<InvoiceMatchingRun> ResolvePartiallyAsync(InvoiceMatchingRun run, IReadOnlyList<Guid> lineIds, ResolutionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(lineIds);
        ArgumentNullException.ThrowIfNull(request);
        return ResolvePartiallyCoreAsync(run, lineIds, request, cancellationToken);
    }

    /// <summary>
    /// Supervisor / CFO override: every discrepant line is accepted and the invoice is released for payment. A reason is
    /// mandatory.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="request">The reason and who overrides.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run after the override.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The run does not block the invoice or the reason is empty.</exception>
    public Task<InvoiceMatchingRun> OverrideAsync(InvoiceMatchingRun run, ResolutionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(request);
        return OverrideCoreAsync(run, request, cancellationToken);
    }

    private static void EnsureBlocking(InvoiceMatchingRun run)
    {
        if (!run.IsCurrent || !run.IsBlocking)
        {
            throw ProcurementErrors.RuleViolation("status", $"A matching run in status {run.Status} has no discrepancy to resolve.");
        }
    }

    /// <summary>
    /// Computes the accrual an accepted line clears: the quantity received and not yet billed, at the order price. Goods that
    /// were never received clear nothing; the invoiced value is then a cost.
    /// </summary>
    /// <param name="line">The accepted line.</param>
    /// <returns>The accrual cleared.</returns>
    private static decimal AccrualCleared(InvoiceMatchLine line)
    {
        if (!line.ReceiptRequired)
        {
            return 0m;
        }

        var billable = Math.Max(MatchAmounts.Round(line.ReceivedQuantity - line.PreviouslyInvoicedQuantity, 4), 0m);
        return MatchAmounts.Round(Math.Min(line.InvoicedQuantity, billable) * line.OrderedUnitPrice, 2);
    }

    private static void Recount(InvoiceMatchingRun run, IReadOnlyList<InvoiceMatchLine> lines) =>
        run.Recount(lines.Count(l => l.IsBlocking), MatchAmounts.Round(lines.Sum(l => l.GrIrAmount), 2));

    private async Task<InvoiceMatchingRun> RequestCreditNoteCoreAsync(InvoiceMatchingRun run, ResolutionRequest request, CancellationToken cancellationToken)
    {
        EnsureBlocking(run);
        var from = run.Status;
        await writer.MarkPendingCreditNoteAsync(run, request.Reason ?? string.Empty, cancellationToken).ConfigureAwait(false);
        var credit = MatchAmounts.Round(request.ExpectedCreditAmount ?? run.VarianceAmount, 2);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["expected_credit_amount"] = ProcurementDecimal.Text(credit) };
        await RecordAsync(run, MatchResolutionActions.RequestCreditNote, (from, run.Status), (request.Reason, request.ActorId), context, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<InvoiceMatchingRun> RematchCoreAsync(InvoiceMatchingRun run, string? reason, Guid? actorId, CancellationToken cancellationToken)
    {
        EnsureBlocking(run);
        var fresh = await runner.RunAsync(run.PassiveInvoiceId, run.PurchaseOrderId, MatchTriggers.Rematch, actorId, cancellationToken).ConfigureAwait(false);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["previous_run_id"] = run.Id };
        await RecordAsync(fresh, MatchResolutionActions.Rematch, (run.Status, fresh.Status), (reason, actorId), context, cancellationToken).ConfigureAwait(false);
        return fresh;
    }

    private async Task<InvoiceMatchingRun> ResolvePartiallyCoreAsync(InvoiceMatchingRun run, IReadOnlyList<Guid> lineIds, ResolutionRequest request, CancellationToken cancellationToken)
    {
        EnsureBlocking(run);
        var from = run.Status;
        var lines = await matchLines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var distinct = lineIds.Distinct().ToList();
        var selected = lines.Where(l => distinct.Contains(l.Id)).ToList();
        if (distinct.Count == 0 || selected.Count != distinct.Count || selected.Exists(l => !l.IsBlocking))
        {
            throw ProcurementErrors.RuleViolation("line_ids", "Choose discrepant lines of this matching run.");
        }

        foreach (var line in selected)
        {
            line.Accept(AccrualCleared(line));
            matchLines.Update(line);
        }

        Recount(run, lines);
        if (run.DiscrepancyCount == 0)
        {
            await writer.ReleaseAsync(run, InvoiceMatchStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        }

        var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["line_ids"] = lineIds, ["remaining_discrepancies"] = run.DiscrepancyCount };
        await RecordAsync(run, MatchResolutionActions.PartialResolution, (from, run.Status), (request.Reason, request.ActorId), context, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<InvoiceMatchingRun> OverrideCoreAsync(InvoiceMatchingRun run, ResolutionRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw ProcurementErrors.RuleViolation("reason", "Give the reason of the override.");
        }

        EnsureBlocking(run);
        var from = run.Status;
        var lines = await matchLines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var accepted = lines.Where(l => l.IsBlocking).ToList();
        foreach (var line in accepted)
        {
            line.Accept(AccrualCleared(line));
            matchLines.Update(line);
        }

        Recount(run, lines);
        await writer.ReleaseAsync(run, InvoiceMatchStatuses.OverrideApproved, cancellationToken).ConfigureAwait(false);
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["accepted_lines"] = accepted.Count,
            ["variance_amount"] = ProcurementDecimal.Text(run.VarianceAmount),
        };
        await RecordAsync(run, MatchResolutionActions.Override, (from, InvoiceMatchStatuses.OverrideApproved), (request.Reason, request.ActorId), context, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private Task RecordAsync(
        InvoiceMatchingRun run,
        string action,
        (string From, string To) transition,
        (string? Reason, Guid? ActorId) author,
        IReadOnlyDictionary<string, object?> context,
        CancellationToken cancellationToken)
    {
        var entry = new InvoiceMatchResolution(run.Id, run.PassiveInvoiceId, action, clock.UtcNow);
        entry.Describe(transition.From, transition.To, author.Reason, author.ActorId, InvoiceMatchJson.Details(context));
        return resolutions.AddAsync(entry, cancellationToken);
    }
}
