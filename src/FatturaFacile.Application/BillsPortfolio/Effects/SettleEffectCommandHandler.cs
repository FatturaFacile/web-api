// <copyright file="SettleEffectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="SettleEffectCommand"/> (Laravel "EffectLifecycle::settle").</summary>
/// <param name="effects">The effects.</param>
/// <param name="cases">The open protest cases.</param>
/// <param name="ledger">The ledger entries.</param>
/// <param name="trail">The audit trail.</param>
/// <param name="reader">The effect reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettleEffectCommandHandler(
    IRepository<PortfolioEffect> effects,
    PortfolioCases cases,
    PortfolioLedger ledger,
    EffectTrail trail,
    EffectReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SettleEffectCommand, EffectDto>
{
    /// <inheritdoc/>
    public Task<EffectDto> Handle(SettleEffectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PortfolioEntry Entry(PortfolioEffect effect, string source, string prefix, DateOnly date, string what, Guid? bank, IReadOnlyList<PortfolioLine> lines) =>
        new(effect, source, prefix, date, "Effetto " + effect.ProtocolNumber + ": " + what, bank, lines);

    private async Task<EffectDto> HandleCoreAsync(SettleEffectCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var receivable = string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal);
        var target = receivable ? EffectStatuses.Collected : EffectStatuses.Paid;
        var from = effect.Status;
        if (!EffectStatuses.CanMove(from, target, effect.EffectType))
        {
            throw BillsPortfolioErrors.IllegalTransition(from, target);
        }

        if (EffectStatuses.IsWithBank(from))
        {
            throw BillsPortfolioErrors.SettleThroughList();
        }

        var date = request.SettledAt.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var bank = request.BankAccountId.Value;
        var amount = effect.Amount;
        var financials = new Dictionary<string, object?>(StringComparer.Ordinal);
        PortfolioEntry? entry;
        if (string.Equals(from, EffectStatuses.InPortfolio, StringComparison.Ordinal))
        {
            entry = Entry(effect, JournalTypes.PortfolioSettlementSource, "EFF-SET", date, receivable ? "incasso" : "pagamento", bank, PortfolioPostingPlanner.DirectSettlement(effect));
        }
        else if (string.Equals(from, EffectStatuses.Endorsed, StringComparison.Ordinal))
        {
            entry = await trail.ContingentRecordedAsync(effect.Id, cancellationToken).ConfigureAwait(false)
                ? Entry(effect, JournalTypes.PortfolioEndorsedCollectionSource, "EFF-GIC", date, "girata incassata dal fornitore", bank: null, PortfolioPostingPlanner.EndorsedCollected(effect))
                : null;
        }
        else
        {
            var recharged = await cases.OpenChargesAsync(effect.Id, cancellationToken).ConfigureAwait(false);
            amount += receivable ? recharged : 0m;
            financials["recharged"] = recharged;
            entry = Entry(effect, JournalTypes.PortfolioRecoverySource, "EFF-REC", date, "incasso dopo insoluto o protesto", bank, PortfolioPostingPlanner.Recovery(effect, amount));
            await cases.CloseAsync(effect.Id, ReopenedInstallment.Recovered, date, cancellationToken).ConfigureAwait(false);
        }

        var journal = entry is null ? null : await ledger.PostAsync(entry, cancellationToken).ConfigureAwait(false);
        effect.Close(target, date, bank);
        effects.Update(effect);
        await trail.RecordAsync(
            new EffectStep(effect.Id, receivable ? EffectLifecycleEvent.Collected : EffectLifecycleEvent.Paid, target, date)
            {
                FromStatus = from,
                Amount = amount,
                JournalEntryId = journal,
                Notes = request.Notes.Value,
                Financials = financials.Count == 0 ? null : financials,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(effect.Id, cancellationToken).ConfigureAwait(false);
    }
}
