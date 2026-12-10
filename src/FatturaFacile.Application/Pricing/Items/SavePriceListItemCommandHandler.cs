// <copyright file="SavePriceListItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// Handles <see cref="SavePriceListItemCommand"/> (Laravel "PriceListItemController::store" and "update"): the item is
/// written and the change lands in the price history, with the reason of the request.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="items">The price list items.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePriceListItemCommandHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    ITenantProvider tenants,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<SavePriceListItemCommand, PriceListItemDto>
{
    /// <inheritdoc/>
    public Task<PriceListItemDto> Handle(SavePriceListItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PriceListItemDto> HandleCoreAsync(SavePriceListItemCommand command, CancellationToken cancellationToken)
    {
        var list = await priceLists.GetByIdAsync(command.ListId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceList), command.ListId);
        var reason = command.Reason.Value;
        PriceListItem item;
        if (command.Id is { } id)
        {
            item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } found && found.PriceListId == list.Id
                ? found
                : throw PricingErrors.Item();
            var before = PriceSnapshot.Of(item);
            PriceListItemApplier.Apply(item, command.Fields);
            items.Update(item);
            await history.ItemUpdatedAsync(item, before, reason, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            item = new PriceListItem(list.Id, list.TenantId ?? tenants.TenantId, command.Fields.ProductId.Value!.Value, command.Fields.Price.Value!.Value);
            PriceListItemApplier.Apply(item, command.Fields);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            await history.ItemCreatedAsync(item, reason, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PriceListItemDto>(item);
    }
}
