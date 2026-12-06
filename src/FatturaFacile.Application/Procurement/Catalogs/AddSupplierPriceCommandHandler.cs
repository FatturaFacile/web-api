// <copyright file="AddSupplierPriceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Adds a price to the list of a catalogue entry (Laravel "SupplierPriceService::addPrice"): two prices of the same quantity
/// break and currency cannot be valid on the same day.
/// </summary>
/// <param name="access">The catalogue access.</param>
/// <param name="prices">The prices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddSupplierPriceCommandHandler(SupplierCatalogAccess access, IRepository<SupplierPriceList> prices, IUnitOfWork unitOfWork)
    : IRequestHandler<AddSupplierPriceCommand, SupplierPriceDto>
{
    /// <summary>
    /// The field a price collision is reported on.
    /// </summary>
    public const string OverlapField = "valid_from";

    /// <inheritdoc />
    public Task<SupplierPriceDto> Handle(AddSupplierPriceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierPriceDto> HandleCoreAsync(AddSupplierPriceCommand request, CancellationToken cancellationToken)
    {
        var catalog = await access.RequireAsync(request.CatalogId, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var currency = (ProcurementInputs.Text(input.Currency.Value) ?? SupplierPriceList.DefaultCurrency).ToUpperInvariant();
        var minQuantity = input.MinQuantity.Value ?? 1m;
        var validFrom = input.ValidFrom.Value!.Value;
        var existing = await access.PricesOfAsync(catalog.Id, cancellationToken).ConfigureAwait(false);
        if (SupplierPriceResolver.HasOverlap(existing, currency, minQuantity, validFrom, input.ValidTo.Value))
        {
            throw ProcurementErrors.RuleViolation(OverlapField, "Another price of this catalogue entry for the same quantity break is valid in the same period.");
        }

        var price = new SupplierPriceList(catalog.Id, currency, minQuantity, input.UnitPrice.Value!.Value, validFrom, input.ValidTo.Value);
        price.AssignTenant(catalog.TenantId);
        await prices.AddAsync(price, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierCatalogPresenter.MapPrice(price);
    }
}
