// <copyright file="CreateComparisonOrdersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Handles <see cref="CreateComparisonOrdersCommand"/> through the purchase order command, so its rules apply.</summary>
/// <param name="data">The tables.</param>
/// <param name="promoter">Creates the products.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="sender">Sends the purchase order commands.</param>
/// <param name="tenants">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="purchaseOrders">The purchase orders, to record where their rate comes from.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateComparisonOrdersCommandHandler(
    ComparisonRepositories data,
    CatalogPromoter promoter,
    CatalogSuppliers suppliers,
    ISender sender,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IRepository<PurchaseOrder> purchaseOrders,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateComparisonOrdersCommand, ComparisonOrdersDto>
{
    private const int DefaultLeadTimeDays = 7;

    /// <summary>Recorded on the order as Laravel does; the purchase order requests do not accept it as a typed source.</summary>
    private const string RateTableSource = "exchange_rates";

    /// <inheritdoc/>
    public Task<ComparisonOrdersDto> Handle(CreateComparisonOrdersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateAsync(request.Input, cancellationToken);
    }

    private async Task<ComparisonOrdersDto> CreateAsync(CreateComparisonOrdersInput input, CancellationToken cancellationToken)
    {
        var quantities = input.Allocations!.GroupBy(a => a.ItemId!.Value).ToDictionary(g => g.Key, g => g.Sum(a => a.Quantity!.Value));
        var ids = quantities.Keys.ToList();
        var items = await data.Items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        if (items.Count != quantities.Count)
        {
            throw CatalogErrors.Missing("item");
        }

        var tenant = tenants.TenantId is { } id ? await data.Tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var baseCurrency = tenant?.DefaultCurrency ?? "EUR";
        var date = input.OrderDate ?? DateOnly.FromDateTime(clock.UtcNow);
        var names = await suppliers.NamesAsync(items.Select(i => i.SupplierId), cancellationToken).ConfigureAwait(false);
        var orders = new List<ComparisonOrderDto>();
        foreach (var group in items.GroupBy(i => (i.SupplierId, i.Currency)))
        {
            var rate = await ComparisonCurrencies.RateAsync(data.Rates, group.Key.Currency, baseCurrency, cancellationToken).ConfigureAwait(false)
                ?? throw CatalogErrors.Invalid("exchange_rate_missing", "allocations", "No exchange rate is available for the currency.");
            var lines = new List<PurchaseOrderLineInput>();
            var productIds = new List<Guid>();
            var lead = 0;
            foreach (var item in group)
            {
                var product = await promoter.PromoteAsync(item, markupPercent: null, salePrice: null, cancellationToken).ConfigureAwait(false);
                productIds.Add(product.ProductId);
                lead = Math.Max(lead, item.LeadTimeDays ?? DefaultLeadTimeDays);
                var offer = new ComparisonOffer
                {
                    ItemId = item.Id,
                    SupplierId = item.SupplierId,
                    SupplierSku = item.SupplierSku,
                    Currency = item.Currency,
                    NetUnit = item.NetPrice,
                    ListUnit = item.NetPrice,
                    Moq = item.Moq,
                    OrderMultiple = item.OrderMultiple,
                };
                var description = ((item.ManufacturerCode is null ? string.Empty : item.ManufacturerCode + " ") + (item.ShortDescription ?? item.SupplierSku)).Trim();
                lines.Add(new PurchaseOrderLineInput
                {
                    Description = CatalogTextReader.Text(description, 255),
                    QuantityOrdered = BestBuyEngine.Evaluate(offer, quantities[item.Id], maxLeadTimeDays: null).EffectiveQuantity,
                    UnitPrice = item.NetPrice,
                    Uom = item.UnitOfMeasure,
                    TaxRate = item.VatRate ?? product.TaxRate,
                });
            }

            var order = await sender.Send(
                new CreateProcurementOrderCommand(new PurchaseOrderInput
                {
                    SupplierId = new Optional<Guid?>(group.Key.SupplierId),
                    OrderDate = new Optional<DateOnly?>(date),
                    ExpectedDeliveryDate = new Optional<DateOnly?>(date.AddDays(lead)),
                    Currency = new Optional<string?>(group.Key.Currency),
                    ExchangeRate = new Optional<decimal?>(rate),
                    ExchangeRateDate = new Optional<DateOnly?>(date),
                    Notes = new Optional<string?>(input.Notes),
                    Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
                }),
                cancellationToken).ConfigureAwait(false);
            await RecordRateSourceAsync(order.Id, cancellationToken).ConfigureAwait(false);
            orders.Add(new ComparisonOrderDto(order.Id, order.PoNumber, group.Key.SupplierId, names.GetValueOrDefault(group.Key.SupplierId), group.Key.Currency, lines.Count, productIds));
        }

        return new ComparisonOrdersDto(orders);
    }

    private async Task RecordRateSourceAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var created = await purchaseOrders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), orderId);
        created.SetExchange(created.ExchangeRate, created.ExchangeRateDate, RateTableSource);
        purchaseOrders.Update(created);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
