// <copyright file="ResolvePricingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Handles <see cref="ResolvePricingQuery"/> (Laravel "PricingResolveController::resolve").
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="engine">The price resolution engine.</param>
/// <param name="clock">The clock.</param>
public sealed class ResolvePricingQueryHandler(
    IRepository<Contact> contacts,
    PriceResolutionEngine engine,
    IDateTimeProvider clock) : IRequestHandler<ResolvePricingQuery, ResolveResultDto>
{
    /// <inheritdoc/>
    public Task<ResolveResultDto> Handle(ResolvePricingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ResolveResultDto> HandleCoreAsync(ResolvePricingQuery query, CancellationToken cancellationToken)
    {
        Contact? customer = null;
        if (query.CustomerId.Value is { } customerId)
        {
            customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("contact", customerId);
        }

        var currency = query.Currency.Value!.ToUpperInvariant();
        var channel = string.IsNullOrEmpty(query.Channel.Value) ? PriceListChannels.Default : query.Channel.Value;
        var date = query.Date.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        var lines = query.Lines.Value!
            .Select(l => new PricingLine(l.ProductId.Value!.Value, l.Quantity.Value!.Value, l.ManualDiscountCascade.Value))
            .ToList();

        var request = new PricingRequest(customer?.Id, customer?.PriceListId, currency, channel, date, lines, DocumentPriceListId: null);
        return await engine.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
