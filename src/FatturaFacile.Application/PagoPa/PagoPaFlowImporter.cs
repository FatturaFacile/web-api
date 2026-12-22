// <copyright file="PagoPaFlowImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Imports a flow of the settlement (FdR): stores it once with its payment lines, each matched with the debt position or installment
/// that carries its payment identifier. A flow that is sent again is returned as it is.
/// </summary>
/// <param name="flows">The flows.</param>
/// <param name="items">The payment lines.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaFlowImporter(
    IRepository<PagoPaFdrFlow> flows,
    IRepository<PagoPaFdrFlowItem> items,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Imports a flow and saves.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="payload">The payload.</param>
    /// <param name="format">"xml" or "json"; guessed when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flow.</returns>
    public Task<PagoPaFdrFlow> ImportAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(payload);
        return ImportCoreAsync(config, payload, format, cancellationToken);
    }

    private static PagoPaFdrFlowItem Line(Guid flowId, PagoPaFlowLine line, IReadOnlyDictionary<string, PagoPaDebtPosition> byPosition, IReadOnlyDictionary<string, (PagoPaInstallment Installment, PagoPaDebtPosition Parent)> byInstallment)
    {
        var item = new PagoPaFdrFlowItem
        {
            FdrFlowId = flowId,
            Iuv = line.Iuv,
            Iur = line.Iur,
            PaidAmountCents = line.AmountCents,
            OutcomeCode = line.OutcomeCode,
            SettlementDate = line.SettlementDate,
        };
        if (byPosition.TryGetValue(line.Iuv, out var position))
        {
            item.DebtPositionId = position.Id;
            item.MatchStatus = Status(line.AmountCents, position.AmountCents);
        }
        else if (byInstallment.TryGetValue(line.Iuv, out var found))
        {
            item.DebtPositionId = found.Parent.Id;
            item.InstallmentId = found.Installment.Id;
            item.MatchStatus = Status(line.AmountCents, found.Installment.AmountCents);
        }

        return item;
    }

    private static string Status(long paid, long owed) =>
        paid == owed ? FdrItemMatchStatuses.Matched : FdrItemMatchStatuses.Mismatch;

    private async Task<PagoPaFdrFlow> ImportCoreAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        var data = PagoPaPayloadReader.Flow(payload, format);
        var configId = config.Id;
        var known = (await flows.ListAsync(f => f.ConfigId == configId && f.FlowId == data.FlowId && !f.IsDeleted, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (known is not null)
        {
            return known;
        }

        var paid = data.Lines.Where(l => string.Equals(l.OutcomeCode, PagoPaFlowAssessor.PaidOutcome, StringComparison.Ordinal)).Sum(l => l.AmountCents);
        var flow = new PagoPaFdrFlow
        {
            ConfigId = configId,
            FlowId = data.FlowId,
            FlowDate = data.FlowDate ?? DateOnly.FromDateTime(clock.UtcNow),
            PspId = data.PspId,
            PspName = data.PspName,
            Iur = data.Iur,
            RegulationDate = data.RegulationDate,
            TotalPaymentsCount = data.TotalPaymentsCount ?? data.Lines.Count,
            TotalAmountCents = data.TotalAmountCents ?? paid,
            RawPayload = payload,
        };
        var (byPosition, byInstallment) = await IndexAsync(configId, data.Lines, cancellationToken).ConfigureAwait(false);
        var lines = data.Lines.Select(l => Line(flow.Id, l, byPosition, byInstallment)).ToList();
        var assessment = PagoPaFlowAssessor.Assess(flow, lines, bankCents: null);
        flow.DiscrepancyCents = assessment.DiscrepancyCents;
        flow.DiscrepancyNotes = PagoPaFlowNotes.Write(assessment.Notes);
        await flows.AddAsync(flow, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            await items.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return flow;
    }

    private async Task<(Dictionary<string, PagoPaDebtPosition> ByPosition, Dictionary<string, (PagoPaInstallment Installment, PagoPaDebtPosition Parent)> ByInstallment)> IndexAsync(
        Guid configId,
        IReadOnlyList<PagoPaFlowLine> lines,
        CancellationToken cancellationToken)
    {
        var iuvs = lines.Select(l => l.Iuv).Distinct(StringComparer.Ordinal).ToList();
        var byPosition = (await positions.ListAsync(p => p.ConfigId == configId && iuvs.Contains(p.Iuv) && !p.IsDeleted, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Iuv, StringComparer.Ordinal);
        var planned = await installments.ListAsync(i => iuvs.Contains(i.Iuv) && !i.IsDeleted, cancellationToken).ConfigureAwait(false);
        var parentIds = planned.Select(i => i.DebtPositionId).Distinct().ToList();
        var parents = (await positions.ListAsync(p => parentIds.Contains(p.Id) && p.ConfigId == configId && !p.IsDeleted, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Id);
        var byInstallment = planned
            .Where(i => parents.ContainsKey(i.DebtPositionId))
            .GroupBy(i => i.Iuv, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (Installment: g.First(), Parent: parents[g.First().DebtPositionId]), StringComparer.Ordinal);
        return (byPosition, byInstallment);
    }
}
