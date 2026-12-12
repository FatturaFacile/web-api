// <copyright file="DeleteDiscountListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="DeleteDiscountListCommand"/>.</summary>
/// <param name="reader">The reader.</param>
/// <param name="listItems">The items of the list.</param>
/// <param name="items">The item repository.</param>
/// <param name="effects">The effects.</param>
/// <param name="lists">The lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDiscountListCommandHandler(
    DiscountListReader reader,
    ListItems listItems,
    IRepository<BillDiscountListItem> items,
    IRepository<PortfolioEffect> effects,
    IRepository<BillDiscountList> lists,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDiscountListCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDiscountListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteDiscountListCommand request, CancellationToken cancellationToken)
    {
        var list = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(list.Status, ListStatuses.Draft, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.ListNotDraft();
        }

        var id = list.Id;
        foreach (var effect in await effects.ListAsync(e => e.CurrentListId == id, cancellationToken).ConfigureAwait(false))
        {
            effect.Unreserve();
            effects.Update(effect);
        }

        foreach (var item in await listItems.OfAsync(id, cancellationToken).ConfigureAwait(false))
        {
            items.Remove(item);
        }

        list.Discard();
        lists.Update(list);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
