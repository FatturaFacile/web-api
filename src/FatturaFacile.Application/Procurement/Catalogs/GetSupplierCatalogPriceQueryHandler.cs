// <copyright file="GetSupplierCatalogPriceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Looks up the applicable price (Laravel "SupplierCatalogController::price"): the price of the highest quantity break not
/// above the quantity among the prices valid on the day, or nothing.
/// </summary>
/// <param name="access">The catalogue access.</param>
/// <param name="calendar">The calendar of the tenant (today is the default day).</param>
public sealed class GetSupplierCatalogPriceQueryHandler(SupplierCatalogAccess access, ITenantCalendar calendar)
    : IRequestHandler<GetSupplierCatalogPriceQuery, SupplierPriceDto?>
{
    /// <inheritdoc />
    public Task<SupplierPriceDto?> Handle(GetSupplierCatalogPriceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierPriceDto?> HandleCoreAsync(GetSupplierCatalogPriceQuery request, CancellationToken cancellationToken)
    {
        var catalog = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var quantity = ProcurementInputs.DecimalNumber(request.Quantity) ?? 1m;
        var day = ProcurementInputs.StrictDay(request.Date) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var prices = await access.PricesOfAsync(catalog.Id, cancellationToken).ConfigureAwait(false);
        var price = SupplierPriceResolver.Resolve(prices, quantity, day);
        return price is null ? null : SupplierCatalogPresenter.MapPrice(price);
    }
}
