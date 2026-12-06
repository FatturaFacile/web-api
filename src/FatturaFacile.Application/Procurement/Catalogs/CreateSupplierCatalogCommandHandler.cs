// <copyright file="CreateSupplierCatalogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Adds an item to the catalogue of a supplier (Laravel "SupplierCatalogController::store").
/// </summary>
/// <param name="catalogs">The catalogue entries.</param>
/// <param name="access">The catalogue access.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSupplierCatalogCommandHandler(IRepository<SupplierCatalog> catalogs, SupplierCatalogAccess access, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierCatalogCommand, SupplierCatalogDto>
{
    /// <inheritdoc />
    public Task<SupplierCatalogDto> Handle(CreateSupplierCatalogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierCatalogDto> HandleCoreAsync(CreateSupplierCatalogCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var catalog = new SupplierCatalog(input.SupplierId.Value!.Value, ProcurementInputs.Text(input.SupplierPartNumber.Value)!, ProcurementInputs.Text(input.Name.Value)!);
        catalog.AssignTenant(tenants.TenantId);
        SupplierCatalogApplier.Apply(catalog, input);
        await catalogs.AddAsync(catalog, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(catalog, cancellationToken).ConfigureAwait(false);
    }
}
