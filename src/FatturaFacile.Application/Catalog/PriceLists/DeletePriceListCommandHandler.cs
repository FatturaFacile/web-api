// <copyright file="DeletePriceListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Handles <see cref="DeletePriceListCommand"/>: the items follow their list (the foreign key cascades); child lists
/// lose their parent link when they are next read, because a deleted parent is invisible.
/// </summary>
/// <param name="priceLists">The price list repository.</param>
/// <param name="items">The item repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePriceListCommandHandler(IRepository<PriceList> priceLists, IRepository<PriceListItem> items, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePriceListCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePriceListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var priceList = await priceLists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), id);
        foreach (var item in await items.ListAsync(i => i.PriceListId == id, cancellationToken).ConfigureAwait(false))
        {
            items.Remove(item);
        }

        priceLists.Remove(priceList);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
