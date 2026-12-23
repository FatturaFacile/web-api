// <copyright file="PagoPaFlowReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// The three way reconciliation of a flow of the settlement: every payment line is matched with its debt position and receipt, a
/// payment whose receipt never arrived is collected from the flow, and the credit of the cumulative transfer (the one given, else the
/// one carrying the IUR of the flow) is compared with what was paid. A clean flow is closed with the credit, the receipts and the
/// positions it settles; anything else stays on the flow as a discrepancy.
/// </summary>
/// <param name="flows">The flows.</param>
/// <param name="matcher">The matcher of the payment lines.</param>
/// <param name="credits">The finder of the bank credit.</param>
/// <param name="closer">Closes what a clean flow settles.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaFlowReconciler(
    IRepository<PagoPaFdrFlow> flows,
    PagoPaFlowMatcher matcher,
    PagoPaBankCreditFinder credits,
    PagoPaFlowCloser closer,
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

        var line = await credits.ResolveAsync(flow, bankLineId, cancellationToken).ConfigureAwait(false);
        var lines = await matcher.MatchAsync(flow, cancellationToken).ConfigureAwait(false);
        await matcher.CollectMissingAsync(flow, lines, line?.Id, cancellationToken).ConfigureAwait(false);
        var assessment = PagoPaFlowAssessor.Assess(flow, lines, line is null ? null : Cents(line));
        flow.MatchedBankTransactionId = line?.Id;
        flow.ReconciliationStatus = assessment.Status;
        flow.DiscrepancyCents = assessment.DiscrepancyCents;
        flow.DiscrepancyNotes = PagoPaFlowNotes.Write(assessment.Notes);
        if (line is not null && string.Equals(assessment.Status, FdrStatuses.Reconciled, StringComparison.Ordinal))
        {
            line.MatchEntity(MatchedEntityType, flow.Id, line.Amount);
            flow.ReconciledAt = clock.UtcNow;
            await closer.CloseAsync(flow, lines, line.Id, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return flow;
    }
}
