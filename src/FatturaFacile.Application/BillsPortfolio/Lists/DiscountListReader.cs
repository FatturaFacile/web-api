// <copyright file="DiscountListReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Finds and presents the lists.</summary>
/// <param name="lists">The lists.</param>
/// <param name="listItems">The items.</param>
/// <param name="effects">The effects.</param>
/// <param name="banks">The bank accounts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DiscountListReader(
    IRepository<BillDiscountList> lists,
    ListItems listItems,
    IRepository<PortfolioEffect> effects,
    IRepository<BankAccount> banks,
    IMapper mapper)
{
    /// <summary>Finds a list that was not deleted.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored list.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The list does not exist or was deleted.</exception>
    public async Task<BillDiscountList> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return list is { Discarded: false } ? list : throw BillsPortfolioErrors.ListNotFound();
    }

    /// <summary>Presents lists with their bank.</summary>
    /// <param name="rows">The lists.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lists without their effects.</returns>
    public Task<IReadOnlyList<DiscountListDto>> PresentAsync(IReadOnlyList<BillDiscountList> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Shows a list with its effects.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    public async Task<DiscountListDto> DetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var list = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        var shown = (await PresentAsync([list], cancellationToken).ConfigureAwait(false))[0];
        var rows = await listItems.OfAsync(id, cancellationToken).ConfigureAwait(false);
        var effectIds = rows.Select(i => i.PortfolioEffectId).ToList();
        var found = (await effects.ListAsync(e => effectIds.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        return shown with
        {
            Items =
            [
                .. rows.Select(i =>
                {
                    var effect = found.GetValueOrDefault(i.PortfolioEffectId);
                    return mapper.Map<DiscountListItemDto>(i) with
                    {
                        ProtocolNumber = effect?.ProtocolNumber,
                        EffectNumber = effect?.EffectNumber,
                        EffectType = effect?.EffectType,
                        DraweeName = effect?.DraweeName,
                    };
                }),
            ],
        };
    }

    private async Task<IReadOnlyList<DiscountListDto>> PresentCoreAsync(IReadOnlyList<BillDiscountList> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(l => l.BankAccountId).Distinct().ToList();
        var accounts = (await banks.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        return
        [
            .. rows.Select(l => mapper.Map<DiscountListDto>(l) with
            {
                Bank = accounts.TryGetValue(l.BankAccountId, out var bank) ? mapper.Map<ListBankDto>(bank) : null,
            }),
        ];
    }
}
