// <copyright file="GetPagoPaReconciliationBoardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="GetPagoPaReconciliationBoardQuery"/>: at most 100 rows of each list.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="flows">The flows.</param>
/// <param name="bankLines">The lines of the bank statements.</param>
/// <param name="reader">The reader of the debt positions.</param>
/// <param name="flowReader">The reader of the flows.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPagoPaReconciliationBoardQueryHandler(
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaRtReceipt> receipts,
    IRepository<PagoPaFdrFlow> flows,
    IRepository<BankStatementLine> bankLines,
    PagoPaDebtPositionReader reader,
    PagoPaFlowReader flowReader,
    IMapper mapper)
    : IRequestHandler<GetPagoPaReconciliationBoardQuery, PagoPaBoardDto>
{
    private const int Limit = 100;
    private const decimal CentsPerEuro = 100m;

    /// <inheritdoc/>
    public Task<PagoPaBoardDto> Handle(GetPagoPaReconciliationBoardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static PagoPaBankCreditDto Credit(BankStatementLine line, Dictionary<Guid, Guid> taken) => new(
        line.Id,
        line.BookingDate,
        (long)Math.Round(line.GrossAmount * CentsPerEuro, 0, MidpointRounding.AwayFromZero),
        line.Description,
        line.Reference,
        line.CounterpartName,
        taken.TryGetValue(line.Id, out var flowId) ? flowId : null);

    private async Task<PagoPaBoardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var open = (await positions.ListAsync(
                p => !p.IsDeleted
                    && (p.GpdSyncStatus == GpdSyncStatuses.Published || p.GpdSyncStatus == GpdSyncStatuses.Updated)
                    && (p.PaymentStatus == PagoPaPaymentStatuses.Unpaid || p.PaymentStatus == PagoPaPaymentStatuses.PartiallyPaid),
                cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.DueDate).ThenBy(p => p.Id).Take(Limit).ToList();
        var presented = await reader.PresentAsync(open, withDetails: false, cancellationToken).ConfigureAwait(false);
        var pending = (await receipts.ListAsync(r => !r.IsDeleted && r.ReconciliationStatus != ReceiptStatuses.Reconciled, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.PaymentTimestamp).ThenBy(r => r.Id).Take(Limit);
        var unsettled = (await flows.ListAsync(f => !f.IsDeleted && f.ReconciliationStatus != FdrStatuses.Reconciled, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(f => f.FlowDate).ThenBy(f => f.Id).Take(Limit).ToList();
        var credits = (await bankLines.ListAsync(l => !l.IsDeleted && !l.Reconciled && l.Direction == BankingVocabulary.Credit, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(l => l.BookingDate).ThenBy(l => l.Id).Take(Limit).ToList();
        var taken = (await flows.ListAsync(f => !f.IsDeleted && f.MatchedBankTransactionId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(f => f.MatchedBankTransactionId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(f => f.Id).First().Id);
        var openFlows = new List<PagoPaFdrFlowDto>(unsettled.Count);
        foreach (var flow in unsettled)
        {
            openFlows.Add(await flowReader.PresentAsync(flow, cancellationToken).ConfigureAwait(false));
        }

        return new PagoPaBoardDto
        {
            OpenPositions = [.. open.Select(p => presented[p.Id])],
            PendingReceipts = [.. pending.Select(mapper.Map<PagoPaRtReceiptDto>)],
            OpenFlows = openFlows,
            BankCredits = [.. credits.Select(l => Credit(l, taken))],
        };
    }

}
