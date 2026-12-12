// <copyright file="DiscountListPresentation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>
/// Presents a draft list to the bank: the effects take the status of the list type, the castelletto is drawn and the entry is posted.
/// </summary>
/// <param name="effects">The effects.</param>
/// <param name="listItems">The items.</param>
/// <param name="castelletto">The castelletto.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="trail">The trail.</param>
/// <param name="lists">The lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DiscountListPresentation(
    IRepository<PortfolioEffect> effects,
    ListItems listItems,
    CastellettoReader castelletto,
    PortfolioLedger ledger,
    EffectTrail trail,
    IRepository<BillDiscountList> lists,
    IUnitOfWork unitOfWork)
{
    /// <summary>Presents the list.</summary>
    /// <param name="list">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PresentAsync(BillDiscountList list, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(list);
        return PresentCoreAsync(list, cancellationToken);
    }

    private async Task PresentCoreAsync(BillDiscountList list, CancellationToken cancellationToken)
    {
        if (!string.Equals(list.Status, ListStatuses.Draft, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.ListNotDraft();
        }

        var rows = await listItems.OfAsync(list.Id, cancellationToken).ConfigureAwait(false);
        if (ListTypes.UsesCastelletto(list.ListType))
        {
            var bank = await castelletto.BankAsync(list.BankAccountId, cancellationToken).ConfigureAwait(false);
            var available = bank.CastellettoCeiling - await castelletto.UsedAsync(bank.Id, cancellationToken).ConfigureAwait(false);
            if (list.BankExposureAmount > available)
            {
                throw BillsPortfolioErrors.CastellettoExceeded(Math.Max(0m, available), list.BankExposureAmount);
            }
        }

        var target = ListTypes.EffectStatusOf(list.ListType);
        var ids = rows.Select(i => i.PortfolioEffectId).ToList();
        var found = (await effects.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        foreach (var row in rows)
        {
            if (!found.TryGetValue(row.PortfolioEffectId, out var effect)
                || !string.Equals(effect.Status, EffectStatuses.InPortfolio, StringComparison.Ordinal)
                || effect.CurrentListId != list.Id)
            {
                throw BillsPortfolioErrors.EffectNotInPortfolio(found.GetValueOrDefault(row.PortfolioEffectId)?.EffectNumber ?? string.Empty);
            }

            if (!EffectStatuses.CanMove(effect.Status, target, effect.EffectType))
            {
                throw BillsPortfolioErrors.IllegalTransition(effect.Status, target);
            }
        }

        var checks = rows.Where(i => EffectTypes.IsCheck(found[i.PortfolioEffectId].EffectType)).Sum(i => i.NominalAmount);
        var totals = new ListTotals(list.TotalNominalAmount, list.BankExposureAmount, list.DiscountInterestAmount, list.CollectionCommissionAmount, list.NetProceedsAmount, list.AverageBankDays);
        var entry = await ledger.PostAsync(
            new PortfolioEntry(
                Effect: null,
                JournalTypes.PortfolioPresentationSource,
                "EFF-PRE",
                list.PresentationDate,
                "Distinta " + list.ListNumber + ": presentazione",
                list.BankAccountId,
                PortfolioPostingPlanner.Presentation(list.ListType, list.TotalNominalAmount - checks, checks, totals))
            {
                SourceId = list.Id,
                Currency = list.Currency,
                DocumentNumber = list.ListNumber,
            },
            cancellationToken).ConfigureAwait(false);

        foreach (var row in rows)
        {
            var effect = found[row.PortfolioEffectId];
            effect.Present(target, list.BankAccountId);
            effects.Update(effect);
            await trail.RecordAsync(
                new EffectStep(effect.Id, EffectLifecycleEvent.Presented, target, list.PresentationDate)
                {
                    FromStatus = EffectStatuses.InPortfolio,
                    Amount = row.NominalAmount,
                    JournalEntryId = entry,
                    ListId = list.Id,
                    Financials = new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["list_number"] = list.ListNumber,
                        ["list_type"] = list.ListType,
                        ["bank_days"] = row.BankDays,
                        ["interest"] = row.InterestAmount,
                        ["commission"] = row.CommissionAmount,
                        ["net"] = row.NetAmount,
                        ["exposure"] = row.ExposureAmount,
                    },
                },
                cancellationToken).ConfigureAwait(false);
        }

        list.Present(entry);
        lists.Update(list);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
