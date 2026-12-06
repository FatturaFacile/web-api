// <copyright file="GetSupplierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Reads a supplier with its category (Laravel "SupplierController::show").
/// </summary>
/// <param name="access">The supplier access.</param>
public sealed class GetSupplierQueryHandler(SupplierAccess access) : IRequestHandler<GetSupplierQuery, SupplierDto>
{
    /// <inheritdoc />
    public Task<SupplierDto> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierDto> HandleCoreAsync(GetSupplierQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }
}
