// <copyright file="DetermineSalesPriceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Handles <see cref="DetermineSalesPriceQuery"/> (Laravel "SalesPricingController::price"): the list price comes from the
/// catalog price resolution (the price list named, else the list of the customer, else the default list; validity periods and
/// quantity breaks apply), then <see cref="SalesPriceEngine"/> applies the discount policies. A product that no list prices
/// gets the list price 0 with the source "none": the product sale price is owned by the products slice, which is not ported
/// yet; the margin guardrail and the pricing trace of the Pricing module are not part of the answer either.
/// </summary>
/// <param name="sender">The mediator (resolves the list price).</param>
/// <param name="policies">The discount policy repository.</param>
/// <param name="rules">The rule repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class DetermineSalesPriceQueryHandler(
    ISender sender,
    IRepository<DiscountPolicy> policies,
    IRepository<DiscountPolicyRule> rules,
    IQueryExecutor executor,
    ITenantCalendar calendar)
    : IRequestHandler<DetermineSalesPriceQuery, SalesPriceDto>
{
    /// <summary>
    /// The price source of a product that no price list prices.
    /// </summary>
    public const string SourceNone = "none";

    /// <summary>
    /// The price source of a price taken from a price list.
    /// </summary>
    public const string SourcePriceList = "price_list";

    /// <inheritdoc/>
    public Task<SalesPriceDto> Handle(DetermineSalesPriceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesPriceDto> HandleCoreAsync(DetermineSalesPriceQuery query, CancellationToken cancellationToken)
    {
        var productId = query.ProductId.Value!.Value;
        var quantity = query.Quantity.Value ?? 1m;
        var day = query.Date.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var contactId = query.ContactId.Value;
        var named = query.DiscountPolicyId.Value;
        var resolved = await sender.Send(
            new ResolvePriceQuery
            {
                ProductId = query.ProductId,
                ContactId = query.ContactId,
                Quantity = new Optional<decimal?>(quantity),
                Date = new Optional<DateTime?>(day.ToDateTime(TimeOnly.MinValue)),
                PriceListId = query.PriceListId,
            },
            cancellationToken).ConfigureAwait(false);
        var candidates = await CandidatesAsync(day, contactId, named, cancellationToken).ConfigureAwait(false);
        var list = resolved.Price is { } price
            ? new ListPriceQuote(price, SourcePriceList, resolved.PriceListId)
            : new ListPriceQuote(0m, SourceNone, PriceListId: null);
        return SalesPriceEngine.Determine(list, candidates, new SalesLineContext(productId, contactId, CustomerGroupId: null, quantity, query.OrderAmount.Value, named));
    }

    private async Task<IReadOnlyList<DiscountCandidate>> CandidatesAsync(DateOnly day, Guid? contactId, Guid? named, CancellationToken cancellationToken)
    {
        var query = policies.Query()
            .Where(p => p.IsActive)
            .Where(p => p.AutoApply || p.Id == named)
            .Where(p => p.ValidFrom == null || p.ValidFrom <= day)
            .Where(p => p.ValidTo == null || p.ValidTo >= day)
            .Where(p => p.ContactId == null || p.ContactId == contactId);
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        var ids = found.Select(p => p.Id).ToList();
        var children = (await rules.ListAsync(r => ids.Contains(r.DiscountPolicyId), cancellationToken).ConfigureAwait(false))
            .ToLookup(r => r.DiscountPolicyId);
        return [.. found.Select(policy => new DiscountCandidate(policy, [.. children[policy.Id]]))];
    }
}
