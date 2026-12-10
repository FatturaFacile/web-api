// <copyright file="SavePriceListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Handles <see cref="SavePriceListCommand"/>: the supplied items replace the stored ones.
/// </summary>
/// <param name="priceLists">The price list repository.</param>
/// <param name="items">The item repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePriceListCommandHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    ITenantProvider tenants,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SavePriceListCommand, PriceListDto>
{
    /// <inheritdoc/>
    public Task<PriceListDto> Handle(SavePriceListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? ToDate(DateTime? value) => value is { } date ? DateOnly.FromDateTime(date) : null;

    private static void Apply(PriceList priceList, SavePriceListCommand command)
    {
        if (command.Name.HasValue)
        {
            priceList.Rename(command.Name.Value!);
        }

        if (command.Currency.HasValue)
        {
            priceList.ChangeCurrency(command.Currency.Value!);
        }

        if (command.IsDefault.HasValue)
        {
            priceList.SetDefault(command.IsDefault.Value ?? false);
        }

        if (command.IsActive.HasValue)
        {
            priceList.SetActive(command.IsActive.Value ?? true);
        }

        if (command.ValidFrom.HasValue || command.ValidTo.HasValue)
        {
            priceList.SetValidity(
                command.ValidFrom.HasValue ? ToDate(command.ValidFrom.Value) : priceList.ValidFrom,
                command.ValidTo.HasValue ? ToDate(command.ValidTo.Value) : priceList.ValidTo);
        }

        if (command.ParentPriceListId.HasValue || command.PriceAdjustmentPercent.HasValue)
        {
            priceList.SetParent(command.ParentPriceListId.Or(priceList.ParentPriceListId), command.PriceAdjustmentPercent.Or(priceList.PriceAdjustmentPercent));
        }

        if (command.Code.HasValue)
        {
            priceList.SetCode(command.Code.Value);
        }

        if (command.Channel.HasValue)
        {
            priceList.SetChannel(command.Channel.Value);
        }

        if (command.RoundingMode.HasValue)
        {
            priceList.SetRoundingMode(command.RoundingMode.Value);
        }

        if (command.Priority.HasValue)
        {
            priceList.SetPriority(command.Priority.Value);
        }
    }

    private async Task<PriceListDto> HandleCoreAsync(SavePriceListCommand command, CancellationToken cancellationToken)
    {
        PriceList priceList;
        IReadOnlyList<PriceListItem> current;
        if (command.Id is { } id)
        {
            priceList = await priceLists.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PriceList), id);
            current = await items.ListAsync(i => i.PriceListId == id, cancellationToken).ConfigureAwait(false);
            Apply(priceList, command);
        }
        else
        {
            priceList = new PriceList(command.Name.Value!, command.Currency.Value!);
            current = [];
            Apply(priceList, command);
            await priceLists.AddAsync(priceList, cancellationToken).ConfigureAwait(false);
        }

        if (command.Items.HasValue)
        {
            foreach (var stale in current)
            {
                items.Remove(stale);
            }

            current = await AddItemsAsync(priceList, command.Items.Value ?? [], cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PriceListProjection.Assemble(mapper, priceList, current);
    }

    private async Task<IReadOnlyList<PriceListItem>> AddItemsAsync(PriceList priceList, IReadOnlyList<PriceListItemInput> inputs, CancellationToken cancellationToken)
    {
        var tenant = priceList.TenantId ?? tenants.TenantId;
        var created = new List<PriceListItem>(inputs.Count);
        foreach (var input in inputs)
        {
            var item = new PriceListItem(priceList.Id, tenant, input.ProductId!.Value, input.Price!.Value);
            item.SetQuantityRange(input.MinQuantity, input.MaxQuantity);
            item.SetDiscount(input.DiscountCascade, input.DiscountMode);
            item.SetValidity(ToDate(input.ValidFrom), ToDate(input.ValidTo));
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
            await history.ItemCreatedAsync(item, reason: null, cancellationToken).ConfigureAwait(false);
            created.Add(item);
        }

        return created;
    }
}
