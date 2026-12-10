// <copyright file="SaveSpecialPriceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Handles <see cref="SaveSpecialPriceCommand"/> (Laravel "PricingCrudController::store" and "update" on the special prices):
/// the price is written and the change lands in the price history, with the reason of the request.
/// </summary>
/// <param name="prices">The special prices.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="history">The price history recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSpecialPriceCommandHandler(
    IRepository<CustomerSpecialPrice> prices,
    ITenantProvider tenants,
    PriceHistoryRecorder history,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveSpecialPriceCommand, CustomerSpecialPriceDto>
{
    /// <inheritdoc/>
    public Task<CustomerSpecialPriceDto> Handle(SaveSpecialPriceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(CustomerSpecialPrice price, SaveSpecialPriceCommand command)
    {
        if (command.CustomerId.HasValue || command.ProductId.HasValue)
        {
            price.Target(command.CustomerId.Or(price.CustomerId) ?? price.CustomerId, command.ProductId.Or(price.ProductId) ?? price.ProductId);
        }

        if (command.Currency.IsFilled())
        {
            price.ChangeCurrency(command.Currency.Value!);
        }

        if (command.FixedPrice.HasValue)
        {
            price.SetFixedPrice(command.FixedPrice.Value);
        }

        if (command.DiscountCascade.HasValue || command.DiscountMode.HasValue)
        {
            price.SetDiscount(
                command.DiscountCascade.HasValue ? PricingRules.NormalizeCascade(command.DiscountCascade) : price.DiscountCascade,
                command.DiscountMode.HasValue ? command.DiscountMode.Value : price.DiscountMode);
        }

        if (command.ValidFrom.HasValue || command.ValidTo.HasValue)
        {
            price.SetValidity(command.ValidFrom.Or(price.ValidFrom), command.ValidTo.Or(price.ValidTo));
        }
    }

    private async Task<CustomerSpecialPriceDto> HandleCoreAsync(SaveSpecialPriceCommand command, CancellationToken cancellationToken)
    {
        var reason = command.Reason.Value;
        CustomerSpecialPrice price;
        if (command.Id is { } id)
        {
            price = await prices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.SpecialPrice();
            var before = PriceSnapshot.Of(price);
            Apply(price, command);
            prices.Update(price);
            await history.SpecialUpdatedAsync(price, before, reason, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            price = new CustomerSpecialPrice(command.CustomerId.Value!.Value, command.ProductId.Value!.Value, command.Currency.Value!);
            price.AssignTenant(tenants.TenantId);
            Apply(price, command);
            await prices.AddAsync(price, cancellationToken).ConfigureAwait(false);
            await history.SpecialCreatedAsync(price, reason, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SpecialPricePresenter.Present(price);
    }
}
