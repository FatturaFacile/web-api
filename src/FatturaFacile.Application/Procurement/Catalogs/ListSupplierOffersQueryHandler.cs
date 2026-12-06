// <copyright file="ListSupplierOffersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Handles <see cref="ListSupplierOffersQuery"/> (Laravel "SupplierCatalogController::offers").
/// </summary>
/// <param name="finder">The offer finder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class ListSupplierOffersQueryHandler(SupplierOfferFinder finder, ITenantCalendar calendar)
    : IRequestHandler<ListSupplierOffersQuery, IReadOnlyList<SupplierOfferDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierOfferDto>> Handle(ListSupplierOffersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierOfferDto>> HandleCoreAsync(ListSupplierOffersQuery request, CancellationToken cancellationToken)
    {
        var quantity = ProcurementInputs.DecimalNumber(request.Quantity) ?? 1m;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var offers = await finder.FindAsync(request.Sku!.Trim(), quantity, today, cancellationToken).ConfigureAwait(false);
        return [.. offers.Select(SupplierOfferFinder.ToDto)];
    }
}
