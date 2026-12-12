// <copyright file="DiscountListPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Chooses the effects of a list and computes its figures (Laravel "DiscountListService::plan").</summary>
/// <param name="effects">The effects.</param>
/// <param name="castelletto">The castelletto.</param>
/// <param name="clock">The clock.</param>
public sealed class DiscountListPlanner(IRepository<PortfolioEffect> effects, CastellettoReader castelletto, IDateTimeProvider clock)
{
    private const decimal DefaultAdvance = 80m;
    private const decimal FullAdvance = 100m;

    /// <summary>Plans a list.</summary>
    /// <param name="body">The request.</param>
    /// <param name="listType">The list type.</param>
    /// <param name="reserve">Whether the effects are being reserved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<ListPlan> PlanAsync(DiscountListRequest body, string listType, bool reserve, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return PlanCoreAsync(body, listType, reserve, cancellationToken);
    }

    private static decimal Round(decimal value) => StampDutyCalculator.Round(value);

    private static void CheckEligible(PortfolioEffect effect, string listType, DateOnly date, bool reserve)
    {
        if (!string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal)
            || !string.Equals(effect.Status, EffectStatuses.InPortfolio, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.EffectNotInPortfolio(effect.EffectNumber);
        }

        if (!ListTypes.Accepts(listType, effect.EffectType))
        {
            throw BillsPortfolioErrors.EffectTypeNotAccepted(effect.EffectNumber, effect.EffectType, listType);
        }

        if (reserve && effect.CurrentListId is not null)
        {
            throw BillsPortfolioErrors.EffectInOtherList(effect.EffectNumber);
        }

        if (!string.Equals(listType, ListTypes.CheckDeposit, StringComparison.Ordinal) && effect.DueDate < date)
        {
            throw BillsPortfolioErrors.EffectAlreadyMatured(effect.EffectNumber);
        }
    }

    private async Task<ListPlan> PlanCoreAsync(DiscountListRequest body, string listType, bool reserve, CancellationToken cancellationToken)
    {
        var ids = (body.EffectIds.Value ?? []).Select(id => Guid.Parse(id, CultureInfo.InvariantCulture)).Distinct().ToList();
        var found = (await effects.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        if (found.Count != ids.Count)
        {
            throw BillsPortfolioErrors.EffectNotFound();
        }

        var bank = await castelletto.BankAsync(body.CompanyBankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var terms = new ListTerms(
            body.PresentationDate.Value ?? DateOnly.FromDateTime(clock.UtcNow),
            Round(body.DiscountRatePercentage.Value ?? 0m),
            string.Equals(listType, ListTypes.SubjectToCollection, StringComparison.Ordinal) ? Round(body.AdvancePercentage.Value ?? DefaultAdvance) : FullAdvance,
            body.ValueDays.Value ?? 0,
            Round(body.CommissionPercentage.Value ?? 0m),
            Round(body.CommissionFixedPerEffect.Value ?? 0m));
        var chosen = ids.ConvertAll(id => found[id]);
        var currencies = chosen.Select(e => e.Currency).Distinct(StringComparer.Ordinal).ToList();
        if (currencies.Count > 1)
        {
            throw BillsPortfolioErrors.MixedCurrency();
        }

        var currency = currencies[0];
        List<(PortfolioEffect Effect, EffectQuote Quote)> rows = [];
        foreach (var effect in chosen)
        {
            CheckEligible(effect, listType, terms.PresentationDate, reserve);
            rows.Add((effect, BillDiscountCalculator.Quote(listType, effect.Amount, effect.DueDate, currency, terms)));
        }

        var nominal = rows.Sum(r => r.Effect.Amount);
        var totals = new ListTotals(
            nominal,
            rows.Sum(r => r.Quote.Exposure),
            rows.Sum(r => r.Quote.Interest),
            rows.Sum(r => r.Quote.Commission),
            rows.Sum(r => r.Quote.Net),
            nominal > 0m ? Round(rows.Sum(r => r.Quote.BankDays * r.Effect.Amount) / nominal) : 0m);
        DateOnly? valueDate = string.Equals(listType, ListTypes.CheckDeposit, StringComparison.Ordinal)
            ? BillDiscountCalculator.ValueDate(terms.PresentationDate, terms.ValueDays)
            : null;
        return new ListPlan(listType, bank.Id, currency, valueDate, terms, totals, rows);
    }
}
