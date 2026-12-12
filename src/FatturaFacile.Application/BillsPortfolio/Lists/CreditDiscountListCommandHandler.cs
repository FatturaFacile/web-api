// <copyright file="CreditDiscountListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="CreditDiscountListCommand"/>: the net proceeds booked at the presentation are confirmed by the bank.</summary>
/// <param name="reader">The reader.</param>
/// <param name="listItems">The items.</param>
/// <param name="effects">The effects.</param>
/// <param name="lists">The lists.</param>
/// <param name="trail">The trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreditDiscountListCommandHandler(
    DiscountListReader reader,
    ListItems listItems,
    IRepository<PortfolioEffect> effects,
    IRepository<BillDiscountList> lists,
    EffectTrail trail,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreditDiscountListCommand, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(CreditDiscountListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DiscountListDto> HandleCoreAsync(CreditDiscountListCommand request, CancellationToken cancellationToken)
    {
        var list = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!ListTypes.UsesCastelletto(list.ListType))
        {
            throw BillsPortfolioErrors.CreditNotApplicable();
        }

        if (!string.Equals(list.Status, ListStatuses.Presented, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.ListNotPresented();
        }

        var date = request.CreditedAt.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        list.Credit(date);
        lists.Update(list);
        var open = (await listItems.OfAsync(list.Id, cancellationToken).ConfigureAwait(false))
            .Where(i => string.Equals(i.Status, ListItemStatuses.Open, StringComparison.Ordinal))
            .ToList();
        var ids = open.ConvertAll(i => i.PortfolioEffectId);
        var found = (await effects.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        foreach (var item in open)
        {
            var effect = found[item.PortfolioEffectId];
            await trail.RecordAsync(
                new EffectStep(effect.Id, EffectLifecycleEvent.BankCredit, effect.Status, date)
                {
                    FromStatus = effect.Status,
                    Amount = item.NetAmount,
                    ListId = list.Id,
                    Financials = new Dictionary<string, object?>(StringComparer.Ordinal) { ["list_number"] = list.ListNumber },
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(list.Id, cancellationToken).ConfigureAwait(false);
    }
}
