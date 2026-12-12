// <copyright file="DiscountListWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Creates a draft list and reserves its effects.</summary>
/// <param name="planner">The planner.</param>
/// <param name="lists">The lists.</param>
/// <param name="items">The items.</param>
/// <param name="effects">The effects.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DiscountListWriter(
    DiscountListPlanner planner,
    IRepository<BillDiscountList> lists,
    IRepository<BillDiscountListItem> items,
    IRepository<PortfolioEffect> effects,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates the draft.</summary>
    /// <param name="body">The request.</param>
    /// <param name="listType">The list type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved list.</returns>
    public async Task<BillDiscountList> CreateAsync(DiscountListRequest body, string listType, CancellationToken cancellationToken)
    {
        var plan = await planner.PlanAsync(body, listType, reserve: true, cancellationToken).ConfigureAwait(false);
        var batch = await lists.CountAsync(cancellationToken: cancellationToken).ConfigureAwait(false) + 1;
        var prefix = string.Create(CultureInfo.InvariantCulture, $"{ListTypes.NumberPrefix(listType)}-{plan.Terms.PresentationDate.Year}-");
        var count = await lists.CountAsync(l => l.ListNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var list = new BillDiscountList(plan.BankAccountId, batch, prefix + (count + 1).ToString("D4", CultureInfo.InvariantCulture), listType, plan.Currency);
        list.Price(plan.Terms, plan.Totals, plan.Rows.Count, plan.ValueDate, body.Notes.Value);
        await lists.AddAsync(list, cancellationToken).ConfigureAwait(false);
        foreach (var (effect, quote) in plan.Rows)
        {
            var item = new BillDiscountListItem(list.Id, effect.Id, effect.DueDate, effect.Amount);
            item.Price(quote);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            effect.Reserve(list.Id);
            effects.Update(effect);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return list;
    }
}
