// <copyright file="SettleDiscountListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>
/// Handles <see cref="SettleDiscountListCommand"/>: the effects that fall due (or the chosen ones, or every cheque at the value date)
/// are collected, the transitory accounts close, the castelletto is released and the list closes when nothing is left open.
/// </summary>
/// <param name="reader">The reader.</param>
/// <param name="listItems">The items.</param>
/// <param name="effects">The effects.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="trail">The trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettleDiscountListCommandHandler(
    DiscountListReader reader,
    ListItems listItems,
    IRepository<PortfolioEffect> effects,
    PortfolioLedger ledger,
    EffectTrail trail,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SettleDiscountListCommand, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(SettleDiscountListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<List<BillDiscountListItem>> ChosenAsync(BillDiscountList list, SettleDiscountListCommand request, bool deposit, DateOnly date, CancellationToken cancellationToken)
    {
        var chosen = (request.EffectIds.Value ?? []).Select(id => Guid.Parse(id, CultureInfo.InvariantCulture)).ToHashSet();
        var rows = (await listItems.OfAsync(list.Id, cancellationToken).ConfigureAwait(false))
            .Where(i => string.Equals(i.Status, ListItemStatuses.Open, StringComparison.Ordinal)
                && (chosen.Count > 0 ? chosen.Contains(i.PortfolioEffectId) : deposit || i.DueDate <= date))
            .ToList();
        return rows.Count > 0 ? rows : throw BillsPortfolioErrors.NothingToSettle();
    }

    private async Task<DiscountListDto> HandleCoreAsync(SettleDiscountListCommand request, CancellationToken cancellationToken)
    {
        var list = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(list.Status, ListStatuses.Presented, StringComparison.Ordinal)
            && !string.Equals(list.Status, ListStatuses.Credited, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.ListNotPresented();
        }

        var date = request.SettledAt.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var deposit = string.Equals(list.ListType, ListTypes.CheckDeposit, StringComparison.Ordinal);
        if (deposit && list.ValueDate is { } value && value > date)
        {
            throw BillsPortfolioErrors.ValueDateNotReached(value);
        }

        var rows = await ChosenAsync(list, request, deposit, date, cancellationToken).ConfigureAwait(false);
        var from = ListTypes.EffectStatusOf(list.ListType);
        var ids = rows.ConvertAll(i => i.PortfolioEffectId);
        var found = (await effects.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        foreach (var row in rows)
        {
            var effect = found[row.PortfolioEffectId];
            if (!string.Equals(effect.Status, from, StringComparison.Ordinal))
            {
                throw BillsPortfolioErrors.EffectNotWithBank(effect.EffectNumber);
            }
        }

        var lines = PortfolioPostingPlanner.ListSettlement(
            list.ListType,
            rows.Sum(i => i.NominalAmount),
            rows.Sum(i => i.ExposureAmount),
            rows.Sum(i => i.CommissionAmount));
        var entry = await ledger.PostAsync(
            new PortfolioEntry(
                Effect: null,
                JournalTypes.PortfolioListSettlementSource,
                "EFF-DSC",
                date,
                "Distinta " + list.ListNumber + ": scadenza",
                list.BankAccountId,
                lines)
            {
                // An item is collected once, so it identifies each partial maturity of the list.
                SourceId = rows[0].Id,
                Currency = list.Currency,
                DocumentNumber = list.ListNumber,
            },
            cancellationToken).ConfigureAwait(false);

        foreach (var row in rows)
        {
            var effect = found[row.PortfolioEffectId];
            effect.Close(EffectStatuses.Collected, date);
            effects.Update(effect);
            listItems.Release(row, ListItemStatuses.Settled);
            await trail.RecordAsync(
                new EffectStep(effect.Id, EffectLifecycleEvent.Collected, EffectStatuses.Collected, date)
                {
                    FromStatus = from,
                    Amount = row.NominalAmount,
                    JournalEntryId = entry,
                    ListId = list.Id,
                    Financials = new Dictionary<string, object?>(StringComparer.Ordinal) { ["list_number"] = list.ListNumber },
                },
                cancellationToken).ConfigureAwait(false);
        }

        list.Settle(entry, date);
        await listItems.CloseIfDoneAsync(list, [.. rows.Select(i => i.Id)], date, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(list.Id, cancellationToken).ConfigureAwait(false);
    }
}
