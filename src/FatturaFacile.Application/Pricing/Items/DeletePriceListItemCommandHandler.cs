// <copyright file="DeletePriceListItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Handles <see cref="DeletePriceListItemCommand"/> (Laravel "PriceListItemController::destroy"): the item is soft-deleted and
/// the price history gets a "deleted" row.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="items">The price list items.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePriceListItemCommandHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork) : IRequestHandler<DeletePriceListItemCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePriceListItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePriceListItemCommand command, CancellationToken cancellationToken)
    {
        var list = await priceLists.GetByIdAsync(command.ListId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), command.ListId);
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) is { } found && found.PriceListId == list.Id
            ? found
            : throw PricingErrors.Item();
        await history.ItemDeletedAsync(item, reason: null, cancellationToken).ConfigureAwait(false);
        items.Remove(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
