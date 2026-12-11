// <copyright file="CreateWarrantyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="CreateWarrantyCommand"/> (Laravel "WarrantyService::create"): the product, the customer and the invoice of
/// the customer must exist, and a serial number has one active warranty per product.
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="products">The products.</param>
/// <param name="contacts">The customers.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="assembler">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWarrantyCommandHandler(
    IRepository<Warranty> warranties,
    IRepository<CatalogProduct> products,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    ITenantProvider tenants,
    WarrantyAssembler assembler,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateWarrantyCommand, WarrantyDto>
{
    /// <inheritdoc/>
    public Task<WarrantyDto> Handle(CreateWarrantyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyDto> HandleCoreAsync(CreateWarrantyCommand command, CancellationToken cancellationToken)
    {
        var productId = command.ProductId.Value!.Value;
        var contactId = command.ContactId.Value!.Value;
        var invoiceId = command.InvoiceId.Value;
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.ProductUnknown();
        }

        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownCustomer();
        }

        if (invoiceId is { } invoice && !await invoices.AnyAsync(i => i.Id == invoice && i.ContactId == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.InvoiceUnknown();
        }

        var serial = command.SerialNumber.Value;
        if (serial is not null
            && await warranties.AnyAsync(w => w.ProductId == productId && w.SerialNumber == serial && w.Status == WarrantyStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.SerialTaken(serial);
        }

        var warranty = new Warranty(productId, contactId, command.StartsOn.Value!.Value, command.EndsOn.Value!.Value);
        warranty.AssignTenant(tenants.TenantId);
        warranty.SetUnit(invoiceId, serial, command.LotNumber.Value);
        warranty.SetCoverage(command.CoverageType.Value ?? WarrantyCoverageTypes.Full, command.CoverageTerms.Value);
        await warranties.AddAsync(warranty, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.BuildAsync([warranty], cancellationToken).ConfigureAwait(false))[0];
    }
}
