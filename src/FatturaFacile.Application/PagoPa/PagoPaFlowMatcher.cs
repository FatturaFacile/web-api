// <copyright file="PagoPaFlowMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Matches the payment lines of a flow of the settlement with their debt positions and receipts, and collects from the flow the
/// payments whose receipt never arrived.
/// </summary>
/// <param name="items">The payment lines.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="poster">The poster of the collections.</param>
public sealed class PagoPaFlowMatcher(
    IRepository<PagoPaFdrFlowItem> items,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    IRepository<PagoPaRtReceipt> receipts,
    PagoPaCollectionPoster poster)
{
    /// <summary>Matches every line of a flow.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked lines.</returns>
    public Task<IReadOnlyList<PagoPaFdrFlowItem>> MatchAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(flow);
        return MatchCoreAsync(flow, cancellationToken);
    }

    /// <summary>Collects the matched payments of a flow that no receipt told about.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="lines">The matched lines of the flow.</param>
    /// <param name="bankLineId">The bank credit of the flow, when known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the payments are applied.</returns>
    public Task CollectMissingAsync(PagoPaFdrFlow flow, IReadOnlyList<PagoPaFdrFlowItem> lines, Guid? bankLineId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(lines);
        return CollectMissingCoreAsync(flow, lines, bankLineId, cancellationToken);
    }

    private async Task<(PagoPaDebtPosition? Position, PagoPaInstallment? Installment)> LocateAsync(Guid configId, string iuv, CancellationToken cancellationToken)
    {
        var direct = (await positions.ListAsync(p => p.ConfigId == configId && p.Iuv == iuv, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (direct is not null)
        {
            return (await positions.GetByIdAsync(direct.Id, cancellationToken).ConfigureAwait(false), null);
        }

        foreach (var listed in await installments.ListAsync(i => i.Iuv == iuv, cancellationToken).ConfigureAwait(false))
        {
            var parent = await positions.GetByIdAsync(listed.DebtPositionId, cancellationToken).ConfigureAwait(false);
            if (parent is { IsDeleted: false } && parent.ConfigId == configId)
            {
                return (parent, await installments.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false));
            }
        }

        return (null, null);
    }

    private async Task<IReadOnlyList<PagoPaFdrFlowItem>> MatchCoreAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        var flowId = flow.Id;
        var configId = flow.ConfigId;
        var listed = await items.ListAsync(i => i.FdrFlowId == flowId, cancellationToken).ConfigureAwait(false);
        var lines = new List<PagoPaFdrFlowItem>(listed.Count);
        foreach (var row in listed)
        {
            var item = (await items.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!;
            lines.Add(item);
            var (position, installment) = await LocateAsync(configId, item.Iuv, cancellationToken).ConfigureAwait(false);
            item.DebtPositionId = position?.Id;
            item.InstallmentId = installment?.Id;
            if (position is null)
            {
                item.MatchStatus = FdrItemMatchStatuses.Unmatched;
                continue;
            }

            if (!string.Equals(item.OutcomeCode, PagoPaFlowAssessor.PaidOutcome, StringComparison.Ordinal))
            {
                item.MatchStatus = FdrItemMatchStatuses.Revoked;
                continue;
            }

            var iuv = item.Iuv;
            var receipt = (await receipts.ListAsync(r => r.ConfigId == configId && r.Iuv == iuv, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(r => r.PaymentTimestamp)
                .FirstOrDefault();
            var expected = receipt?.PaidAmountCents ?? installment?.AmountCents ?? position.AmountCents;
            item.MatchStatus = item.PaidAmountCents == expected ? FdrItemMatchStatuses.Matched : FdrItemMatchStatuses.Mismatch;
        }

        return lines;
    }

    private async Task CollectMissingCoreAsync(PagoPaFdrFlow flow, IReadOnlyList<PagoPaFdrFlowItem> lines, Guid? bankLineId, CancellationToken cancellationToken)
    {
        var configId = flow.ConfigId;
        foreach (var item in lines.Where(l => string.Equals(l.MatchStatus, FdrItemMatchStatuses.Matched, StringComparison.Ordinal)))
        {
            var iuv = item.Iuv;
            if (await receipts.AnyAsync(r => r.ConfigId == configId && r.Iuv == iuv, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var (position, installment) = await LocateAsync(configId, iuv, cancellationToken).ConfigureAwait(false);
            if (position is null || !PagoPaSettlement.CanReceive(position) || string.Equals(installment?.Status, PagoPaInstallmentStatuses.Paid, StringComparison.Ordinal))
            {
                continue;
            }

            var paidOn = item.SettlementDate ?? flow.RegulationDate ?? flow.FlowDate;
            _ = await poster.PostAsync(position, item.PaidAmountCents, paidOn.ToDateTime(TimeOnly.MinValue), "PAGOPA-FDR-" + item.Iur + "-" + iuv, bankLineId, cancellationToken).ConfigureAwait(false);
            var positionId = position.Id;
            var plan = new List<PagoPaInstallment>();
            foreach (var row in await installments.ListAsync(i => i.DebtPositionId == positionId, cancellationToken).ConfigureAwait(false))
            {
                plan.Add((await installments.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!);
            }

            PagoPaSettlement.Apply(position, installment, plan, item.PaidAmountCents);
        }
    }
}
