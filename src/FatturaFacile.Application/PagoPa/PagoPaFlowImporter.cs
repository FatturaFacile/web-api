// <copyright file="PagoPaFlowImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Imports a flow of the settlement (FdR): stores it once with its payment lines, which <see cref="PagoPaFlowReconciler"/> then
/// matches with the debt positions. A flow that is sent again is returned as it is.
/// </summary>
/// <param name="flows">The flows.</param>
/// <param name="items">The payment lines.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaFlowImporter(
    IRepository<PagoPaFdrFlow> flows,
    IRepository<PagoPaFdrFlowItem> items,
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

    private static PagoPaFdrFlowItem Line(Guid flowId, PagoPaFlowLine source) => new()
    {
        FdrFlowId = flowId,
        Iuv = source.Iuv,
        Iur = source.Iur,
        PaidAmountCents = source.AmountCents,
        OutcomeCode = source.OutcomeCode,
        SettlementDate = source.SettlementDate,
        MatchStatus = FdrItemMatchStatuses.Unmatched,
    };

    private async Task<PagoPaFdrFlow> ImportCoreAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        var data = PagoPaPayloadReader.Flow(payload, format);
        var configId = config.Id;
        var known = (await flows.ListAsync(f => f.ConfigId == configId && f.FlowId == data.FlowId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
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
        await flows.AddAsync(flow, cancellationToken).ConfigureAwait(false);
        foreach (var line in data.Lines)
        {
            await items.AddAsync(Line(flow.Id, line), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return flow;
    }
}
