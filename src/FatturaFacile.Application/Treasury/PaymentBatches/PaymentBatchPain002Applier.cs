// <copyright file="PaymentBatchPain002Applier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Applies a pain.002 status report to a payment batch (Laravel "PaymentFactoryService::applyPain002"). With no batch given, the batch is
/// the one whose pain.001 message the report answers. The payments the bank accepted are executed, the ones it rejected are closed with
/// the ISO 20022 reason code, and the others stay pending. The changes are not saved here.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="outcomes">The outcome applier.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PaymentBatchPain002Applier(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    PaymentBatchOutcomeApplier outcomes,
    ITenantCalendar calendar)
{
    /// <summary>
    /// Applies a report to a batch, or to the batch whose message it answers.
    /// </summary>
    /// <param name="xml">The text of the report.</param>
    /// <param name="batchId">The batch the report answers, or <see langword="null"/> to find it by the message of the report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch and its payments.</returns>
    /// <exception cref="FieldRuleViolationException">No batch matches, the report answers another message, or the batch waits for no outcome.</exception>
    public Task<PaymentBatchResult> ApplyAsync(string xml, Guid? batchId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(xml);
        return ApplyCoreAsync(xml, batchId, mustMatch: true, cancellationToken)!;
    }

    /// <summary>
    /// Applies a report to the batch whose message it answers, when there is one.
    /// </summary>
    /// <param name="xml">The text of the report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch and its payments, or <see langword="null"/> when no exported batch matches the report.</returns>
    public Task<PaymentBatchResult?> ApplyIfKnownAsync(string xml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(xml);
        return ApplyCoreAsync(xml, batchId: null, mustMatch: false, cancellationToken);
    }

    private static bool SameMessage(PaymentBatch batch, string? original) =>
        original is not null && string.Equals(original, batch.Pain001MessageId, StringComparison.Ordinal);

    private async Task<PaymentBatch?> FindAsync(Pain002ReportDto report, Guid? batchId, CancellationToken cancellationToken)
    {
        if (batchId is { } id)
        {
            return await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TreasuryErrors.PaymentBatchNotFound();
        }

        var original = report.OriginalMessageId;
        return original is null ? null : (await batches.ListAsync(b => b.Pain001MessageId == original, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
    }

    private async Task<PaymentBatchResult?> ApplyCoreAsync(string xml, Guid? batchId, bool mustMatch, CancellationToken cancellationToken)
    {
        var report = Pain002Reader.Parse(xml);
        var batch = await FindAsync(report, batchId, cancellationToken).ConfigureAwait(false);
        if (batch is null)
        {
            return mustMatch ? throw TreasuryErrors.Pain002UnknownBatch(report.OriginalMessageId) : null;
        }

        if (!SameMessage(batch, report.OriginalMessageId))
        {
            throw TreasuryErrors.Pain002Mismatch(report.OriginalMessageId, batch.BatchReference);
        }

        var stored = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var executed = new HashSet<Guid>();
        var rejected = new Dictionary<Guid, PaymentLineRejection>();
        foreach (var line in stored.Where(l => string.Equals(l.Status, PaymentLineStatuses.Pending, StringComparison.Ordinal)))
        {
            var transaction = report.Transactions.FirstOrDefault(t => string.Equals(t.EndToEndId, line.EndToEndId, StringComparison.Ordinal));
            var code = transaction?.Status ?? report.GroupStatus;
            var outcome = code is null ? Pain002Reader.Pending : Pain002Reader.OutcomeOf(code);
            if (string.Equals(outcome, Pain002Reader.Accepted, StringComparison.Ordinal))
            {
                _ = executed.Add(line.Id);
            }
            else if (string.Equals(outcome, Pain002Reader.Rejected, StringComparison.Ordinal))
            {
                rejected[line.Id] = new PaymentLineRejection(transaction?.ReasonCode ?? "RJCT", Info: null);
            }
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var payload = JsonSerializer.Serialize(new { report });
        var answer = new PaymentBankOutcome(report.MessageId ?? string.Empty, report.GroupStatus ?? string.Empty, today, payload);
        await outcomes.ApplyAsync(batch, stored, executed, rejected, answer, cancellationToken).ConfigureAwait(false);
        return new PaymentBatchResult(batch, stored);
    }
}
