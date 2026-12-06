// <copyright file="GetSupplierCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Gets a catalogue entry with its prices (Laravel "SupplierCatalogController::show").
/// </summary>
/// <param name="access">The catalogue access.</param>
public sealed class GetSupplierCatalogQueryHandler(SupplierCatalogAccess access) : IRequestHandler<GetSupplierCatalogQuery, SupplierCatalogDto>
{
    /// <inheritdoc />
    public Task<SupplierCatalogDto> Handle(GetSupplierCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierCatalogDto> HandleCoreAsync(GetSupplierCatalogQuery request, CancellationToken cancellationToken)
    {
        var catalog = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(catalog, cancellationToken).ConfigureAwait(false);
    }
}
