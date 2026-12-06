// <copyright file="UpdateSupplierCatalogCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Changes the fields that were sent of a catalogue entry (Laravel "SupplierCatalogController::update").
/// </summary>
/// <param name="access">The catalogue access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierCatalogCommandHandler(SupplierCatalogAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierCatalogCommand, SupplierCatalogDto>
{
    /// <inheritdoc />
    public Task<SupplierCatalogDto> Handle(UpdateSupplierCatalogCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierCatalogDto> HandleCoreAsync(UpdateSupplierCatalogCommand request, CancellationToken cancellationToken)
    {
        var catalog = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        SupplierCatalogApplier.Apply(catalog, request.Input);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(catalog, cancellationToken).ConfigureAwait(false);
    }
}
