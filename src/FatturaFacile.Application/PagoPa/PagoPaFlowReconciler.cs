// <copyright file="PagoPaFlowReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Matches a flow of the settlement with the bank credit that carried its money. With no credit given, the credit of the same amount
/// that is nearest to the regulation date is taken. A flow whose payments are all known and whose credit agrees with its total is
/// reconciled, and so are the receipts and the debt positions it settles.
/// </summary>
/// <param name="flows">The flows.</param>
/// <param name="items">The payment lines.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="bankLines">The lines of the bank statements.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaFlowReconciler(
    IRepository<PagoPaFdrFlow> flows,
    IRepository<PagoPaFdrFlowItem> items,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaRtReceipt> receipts,
    IRepository<BankStatementLine> bankLines,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The kind of record a bank line is matched to.</summary>
    public const string MatchedEntityType = "pagopa_fdr_flow";

    private const decimal CentsPerEuro = 100m;

    /// <summary>Reconciles a flow and saves.</summary>
    /// <param name="flowId">The flow.</param>
    /// <param name="bankLineId">The bank credit; chosen automatically when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked flow.</returns>
    public Task<PagoPaFdrFlow> ReconcileAsync(Guid flowId, Guid? bankLineId, CancellationToken cancellationToken) =>
        ReconcileCoreAsync(flowId, bankLineId, cancellationToken);

    private static long Cents(BankStatementLine line) => (long)Math.Round(line.GrossAmount * CentsPerEuro, 0, MidpointRounding.AwayFromZero);

    private async Task<PagoPaFdrFlow> ReconcileCoreAsync(Guid flowId, Guid? bankLineId, CancellationToken cancellationToken)
    {
        var flow = await flows.GetByIdAsync(flowId, cancellationToken).ConfigureAwait(false);
        if (flow is not { IsDeleted: false })
        {
            throw PagoPaErrors.FdrFlowNotFound();
        }

        if (string.Equals(flow.ReconciliationStatus, FdrStatuses.Reconciled, StringComparison.Ordinal))
        {
            return flow;
        }

        var line = await ResolveAsync(flow, bankLineId, cancellationToken).ConfigureAwait(false);
        var lines = await items.ListAsync(i => i.FdrFlowId == flowId && !i.IsDeleted, cancellationToken).ConfigureAwait(false);
        var assessment = PagoPaFlowAssessor.Assess(flow, lines, line is null ? null : Cents(line));
        List<string> notes = [.. assessment.Notes];
        if (line is null)
        {
            notes.Add("No bank credit matches the total of the flow.");
        }

        flow.MatchedBankTransactionId = line?.Id;
        flow.ReconciliationStatus = assessment.Status;
        flow.DiscrepancyCents = assessment.DiscrepancyCents;
        flow.DiscrepancyNotes = PagoPaFlowNotes.Write(notes);
        if (line is not null && assessment.Status is FdrStatuses.Matched or FdrStatuses.Reconciled)
        {
            line.MatchEntity(MatchedEntityType, flow.Id, line.Amount);
        }

        if (string.Equals(assessment.Status, FdrStatuses.Reconciled, StringComparison.Ordinal))
        {
            flow.ReconciledAt = clock.UtcNow;
            await SettleAsync(flow, lines, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return flow;
    }

    private async Task<BankStatementLine?> ResolveAsync(PagoPaFdrFlow flow, Guid? bankLineId, CancellationToken cancellationToken)
    {
        var wanted = bankLineId ?? flow.MatchedBankTransactionId;
        if (wanted is { } id)
        {
            var line = await bankLines.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            var taken = await flows.AnyAsync(f => f.MatchedBankTransactionId == id && f.Id != flow.Id && !f.IsDeleted, cancellationToken).ConfigureAwait(false);
            var free = line is { Reconciled: false } || (line is not null && line.MatchedDocumentId == flow.Id);
            return line is { IsDeleted: false } && string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal) && !taken && free
                ? line
                : throw PagoPaErrors.InvalidBankLine();
        }

        return await FindCreditAsync(flow, cancellationToken).ConfigureAwait(false);
    }

    private async Task<BankStatementLine?> FindCreditAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        var used = (await flows.ListAsync(f => f.MatchedBankTransactionId != null && !f.IsDeleted, cancellationToken).ConfigureAwait(false))
            .Select(f => f.MatchedBankTransactionId)
            .ToHashSet();
        var credits = await bankLines.ListAsync(l => l.Direction == BankingVocabulary.Credit && !l.Reconciled && !l.IsDeleted, cancellationToken).ConfigureAwait(false);
        var day = flow.RegulationDate ?? flow.FlowDate;
        var chosen = credits
            .Where(l => Cents(l) == flow.TotalAmountCents && !used.Contains(l.Id))
            .OrderBy(l => Math.Abs(l.BookingDate.DayNumber - day.DayNumber))
            .ThenBy(l => l.Id)
            .FirstOrDefault();
        return chosen is null ? null : await bankLines.GetByIdAsync(chosen.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task SettleAsync(PagoPaFdrFlow flow, IReadOnlyList<PagoPaFdrFlowItem> lines, CancellationToken cancellationToken)
    {
        var configId = flow.ConfigId;
        var paid = lines.Where(l => string.Equals(l.OutcomeCode, PagoPaFlowAssessor.PaidOutcome, StringComparison.Ordinal)).ToList();
        var iuvs = paid.Select(l => l.Iuv).Distinct(StringComparer.Ordinal).ToList();
        foreach (var positionId in paid.Select(l => l.DebtPositionId).OfType<Guid>().Distinct())
        {
            var position = await positions.GetByIdAsync(positionId, cancellationToken).ConfigureAwait(false);
            if (position is { IsDeleted: false } && string.Equals(position.PaymentStatus, PagoPaPaymentStatuses.PaidRt, StringComparison.Ordinal))
            {
                position.PaymentStatus = PagoPaPaymentStatuses.ReconciledFdr;
            }
        }

        var known = await receipts.ListAsync(r => r.ConfigId == configId && iuvs.Contains(r.Iuv) && r.ReconciliationStatus == ReceiptStatuses.Matched && !r.IsDeleted, cancellationToken).ConfigureAwait(false);
        foreach (var listed in known)
        {
            var receipt = await receipts.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false);
            receipt!.ReconciliationStatus = ReceiptStatuses.Reconciled;
        }
    }
}
